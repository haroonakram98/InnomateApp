using AutoMapper;
using InnomateApp.Application.DTOs;
using InnomateApp.Application.Interfaces;
using InnomateApp.Domain.Entities;

namespace InnomateApp.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly IStockSummaryRepository _stockRepo;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ProductService(
            IProductRepository productRepo,
            IStockSummaryRepository stockRepo,
            IUnitOfWork uow,
            IMapper mapper)
        {
            _productRepo = productRepo;
            _stockRepo = stockRepo;
            _uow = uow;
            _mapper = mapper;
        }

        // ✅ Get all products with stock
        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _productRepo.GetProductsWithCategoryAsync();
            return products.Select(p => _mapper.Map<ProductDto>(p)).ToList();
        }

        // ✅ Get single product by ID
        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _productRepo.GetProductWithStockInfoAsync(id);
            if (product == null)
                return null;

            return _mapper.Map<ProductDto>(product);
        }

        // ✅ Create new product + initialize StockSummary
        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            var createdProduct = await _productRepo.AddAsync(product);
            await _uow.SaveChangesAsync();

            var stock = StockSummary.Create(createdProduct.TenantId, createdProduct.ProductId);
            await _stockRepo.AddAsync(stock);
            await _uow.SaveChangesAsync();

            var withStock = await _productRepo.GetProductWithStockInfoAsync(createdProduct.ProductId);
            return _mapper.Map<ProductDto>(withStock ?? createdProduct);
        }

        // ✅ Update product details
        public async Task<ProductDto> UpdateAsync(UpdateProductDto dto)
        {
            var product = await _productRepo.GetByIdAsync(dto.ProductId);
            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            _mapper.Map(dto, product);
            
            // Fixed: Await the update task properly
            await _productRepo.UpdateAsync(product);
            await _uow.SaveChangesAsync();

            // Re-fetch to get included data (Category, etc)
            var updatedProduct = await _productRepo.GetProductWithStockInfoAsync(product.ProductId);

            // Return the updated DTO so the store can update its state
            return _mapper.Map<ProductDto>(updatedProduct);
        }

        // ✅ Delete product (and its stock summary)
        public async Task<int> DeleteAsync(int id)
        {
            var product = await _productRepo.GetByIdtWithStockSummaryAsync(id);
            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            if (product.StockSummary != null)
                await _stockRepo.DeleteAsync(product.StockSummary);

            await _productRepo.DeleteAsync(product);
            await _uow.SaveChangesAsync();
            return id;
        }
        public Task DeactivateAsync(int id)
        {
            return _productRepo.DeactivateAsync(id);
        }

        public async Task<IEnumerable<ProductStockDto>> GetProductsForSale()
        {
            var products = await _productRepo.GetProductsWithCategoryAsync();

            return products.Select(p => new ProductStockDto
            {
                ProductId = p.ProductId,
                Name = p.Name,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name,
                SKU = p.SKU,
                ReorderLevel = p.ReorderLevel,
                IsActive = p.IsActive,
                DefaultSalePrice = p.DefaultSalePrice,
                StockSummary = p.StockSummary == null
            ? null
            : new StockSummaryDto
            {
                ProductId = p.StockSummary.ProductId,
                Balance = p.StockSummary.Balance,
                TotalIn = p.StockSummary.TotalIn,
                TotalOut = p.StockSummary.TotalOut,
                AverageCost = p.StockSummary.AverageCost,
                TotalValue = p.StockSummary.TotalValue,
                LastUpdated = p.StockSummary.LastUpdated
            }
            }).ToList();
        }
    }
}
