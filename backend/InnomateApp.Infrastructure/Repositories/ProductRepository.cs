using InnomateApp.Application.Interfaces;
using InnomateApp.Domain.Entities;
using InnomateApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InnomateApp.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }

        public async Task<Product?> GetByIdtWithStockSummaryAsync(int id)
        {
            return await _context.Products
                .AsNoTracking()
                .Include(p => p.StockSummary)
                .Where(p => p.IsActive && p.ProductId == id)
                .SingleOrDefaultAsync();
        }

        public async Task<IReadOnlyList<Product>> GetProductsWithCategoryAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .AsNoTracking()
                .ToListAsync();

            await AttachStockSummariesAsync(products);
            return products;
        }

        public async Task<Product?> GetProductWithStockInfoAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return null;

            product.StockSummary = await _context.StockSummaries
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(ss => ss.ProductId == id);

            return product;
        }

        public async Task<IReadOnlyList<Product>> GetLowStockProductsAsync()
        {
            return await _context.Products
                .Include(p => p.StockSummary)
                .Where(p => p.IsActive && p.StockSummary != null && p.StockSummary.Balance <= p.ReorderLevel)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> ProductSkuExistsAsync(string sku)
        {
            return await _context.Products
                .AnyAsync(p => p.SKU == sku);
        }

        public async Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive &&
                           (p.Name.Contains(searchTerm) ||
                            p.SKU != null && p.SKU.Contains(searchTerm)))
                .AsNoTracking()
                .ToListAsync();

            await AttachStockSummariesAsync(products);
            return products;
        }

        private async Task AttachStockSummariesAsync(IReadOnlyList<Product> products)
        {
            if (products.Count == 0)
                return;

            var productIds = products.Select(p => p.ProductId).ToList();
            var summaries = await _context.StockSummaries
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(ss => productIds.Contains(ss.ProductId))
                .ToListAsync();

            var byProductId = summaries.ToDictionary(ss => ss.ProductId);
            foreach (var product in products)
            {
                if (byProductId.TryGetValue(product.ProductId, out var summary))
                    product.StockSummary = summary;
            }
        }
        public async Task DeactivateAsync(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product is null)
                throw new KeyNotFoundException($"Product with id {id} not found.");

            product.IsActive = false;

            await _context.SaveChangesAsync();
        }

        public async Task<int> CountAsync()
        {
            return await _context.Products.CountAsync(p => p.IsActive);
        }

        public async Task<int> CountLowStockAsync()
        {
            return await _context.Products
                 .Where(p => p.IsActive && p.StockSummary != null && p.StockSummary.Balance <= p.ReorderLevel)
                 .CountAsync();
        }
    }
}
