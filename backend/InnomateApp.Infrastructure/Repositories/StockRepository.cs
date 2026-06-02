using InnomateApp.Application.Interfaces;
using InnomateApp.Domain.Entities;
using InnomateApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnomateApp.Infrastructure.Repositories
{
    public class StockRepository : GenericRepository<StockSummary>, IStockRepository
    {
        public StockRepository(AppDbContext context) : base(context) { }

        public async Task<StockSummary?> GetStockSummaryByProductIdAsync(int productId)
        {
            return await _context.StockSummaries
                .FirstOrDefaultAsync(ss => ss.ProductId == productId);
        }

        public async Task<StockSummary?> GetStockSummaryByProductIdIgnoreTenantAsync(int productId)
        {
            return await _context.StockSummaries
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(ss => ss.ProductId == productId);
        }

        public async Task ApplyStockInAsync(int productId, decimal quantity, decimal unitCost)
        {
            var product = await _context.Products
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            var productTenantId = product?.TenantId ?? 0;

            // Ignore tenant filter so we always find/update the row for this product
            var stockSummary = await _context.StockSummaries
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(ss => ss.ProductId == productId);

            if (stockSummary == null)
            {
                stockSummary = StockSummary.Create(productTenantId, productId);
                stockSummary.TotalIn = quantity;
                stockSummary.TotalOut = 0;
                stockSummary.Balance = quantity;
                stockSummary.AverageCost = unitCost;
                stockSummary.TotalValue = quantity * unitCost;
                await _context.StockSummaries.AddAsync(stockSummary);
                return;
            }

            if (productTenantId > 0 && stockSummary.TenantId == 0)
            {
                stockSummary.SetTenantId(productTenantId);
            }

            var totalQuantity = stockSummary.Balance + quantity;
            var totalValue = (stockSummary.Balance * stockSummary.AverageCost) + (quantity * unitCost);

            stockSummary.TotalIn += quantity;
            stockSummary.Balance = totalQuantity;
            stockSummary.AverageCost = totalQuantity > 0 ? totalValue / totalQuantity : 0;
            stockSummary.TotalValue = stockSummary.Balance * stockSummary.AverageCost;
            stockSummary.LastUpdated = DateTime.UtcNow;
        }

        public async Task ApplyStockOutAsync(int productId, decimal quantity)
        {
            var stockSummary = await _context.StockSummaries
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(ss => ss.ProductId == productId);

            if (stockSummary == null || stockSummary.Balance < quantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for product {productId}. Balance: {stockSummary?.Balance ?? 0}, Requested: {quantity}");
            }

            stockSummary.TotalOut += quantity;
            stockSummary.Balance -= quantity;
            stockSummary.TotalValue = stockSummary.Balance * stockSummary.AverageCost;
            stockSummary.LastUpdated = DateTime.UtcNow;
        }

        public async Task UpdateStockSummaryAsync(StockSummary stockSummary)
        {
            var existing = await _context.StockSummaries
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(ss => ss.ProductId == stockSummary.ProductId);

            if (existing == null)
            {
                await _context.StockSummaries.AddAsync(stockSummary);
                return;
            }

            if (stockSummary.TenantId > 0 && existing.TenantId == 0)
            {
                existing.SetTenantId(stockSummary.TenantId);
            }

            existing.TotalIn = stockSummary.TotalIn;
            existing.TotalOut = stockSummary.TotalOut;
            existing.Balance = stockSummary.Balance;
            existing.AverageCost = stockSummary.AverageCost;
            existing.TotalValue = stockSummary.TotalValue;
            existing.LastUpdated = stockSummary.LastUpdated;
        }

        public async Task AddStockTransactionAsync(StockTransaction transaction)
        {
            await _context.StockTransactions.AddAsync(transaction);
        }

        public async Task<IReadOnlyList<StockTransaction>> GetStockTransactionsByProductAsync(int productId)
        {
            return await _context.StockTransactions
                .IgnoreQueryFilters()
                .Where(st => st.ProductId == productId)
                .OrderByDescending(st => st.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IReadOnlyList<PurchaseDetail>> GetAvailableBatchesForProductAsync(int productId)
        {
            return await _context.PurchaseDetails
                .IgnoreQueryFilters()
                .Include(pd => pd.Purchase)
                .Where(pd => pd.ProductId == productId
                    && pd.RemainingQty > 0
                    && pd.Purchase != null
                    && pd.Purchase.Status == "Received")
                .OrderBy(pd => pd.Purchase!.PurchaseDate)
                .ThenBy(pd => pd.PurchaseDetailId)
                .ToListAsync();
        }

        public async Task<PurchaseDetail?> GetPurchaseDetailForFifoAsync(int purchaseDetailId)
        {
            return await _context.PurchaseDetails
                .Include(pd => pd.Product)
                .FirstOrDefaultAsync(pd => pd.PurchaseDetailId == purchaseDetailId);
        }
        public async Task<PurchaseDetail?> GetPurchaseDetailByIdAsync(int purchaseDetailId)
        {
            return await _context.PurchaseDetails
                .Include(pd => pd.Purchase)
                .Include(pd => pd.Product)
                .FirstOrDefaultAsync(pd => pd.PurchaseDetailId == purchaseDetailId);
        }

        // ========================================================================
        // ✅ CRITICAL: Update Purchase Detail (FIFO Deduction)
        // ========================================================================

        /// <summary>
        /// Updates a purchase detail - typically used to update RemainingQty after FIFO deduction
        /// </summary>
        public async Task UpdatePurchaseDetailAsync(PurchaseDetail purchaseDetail)
        {
            try
            {
                // Validate that RemainingQty doesn't go negative
                if (purchaseDetail.RemainingQty < 0)
                {
                    throw new InvalidOperationException(
                        $"RemainingQty cannot be negative for PurchaseDetail {purchaseDetail.PurchaseDetailId}. " +
                        $"Current value: {purchaseDetail.RemainingQty}");
                }

                // Validate that RemainingQty doesn't exceed original Quantity
                if (purchaseDetail.RemainingQty > purchaseDetail.Quantity)
                {
                    throw new InvalidOperationException(
                        $"RemainingQty ({purchaseDetail.RemainingQty}) cannot exceed " +
                        $"original Quantity ({purchaseDetail.Quantity}) for PurchaseDetail {purchaseDetail.PurchaseDetailId}");
                }

                // Mark as modified
                _context.PurchaseDetails.Update(purchaseDetail);

                //_logger.LogDebug(
                //    "Updated PurchaseDetail {Id}: Product {ProductId}, RemainingQty {Remaining}/{Total}",
                //    purchaseDetail.PurchaseDetailId,
                //    purchaseDetail.ProductId,
                //    purchaseDetail.RemainingQty,
                //    purchaseDetail.Quantity);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                //_logger.LogError(ex,
                //    "Concurrency error updating PurchaseDetail {Id}. " +
                //    "Another process may have modified this record.",
                //    purchaseDetail.PurchaseDetailId);
                throw new InvalidOperationException(
                    "Stock batch was modified by another transaction. Please retry.", ex);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error updating PurchaseDetail {Id}",
                //    purchaseDetail.PurchaseDetailId);
                throw;
            }
        }
        public async Task UpdatePurchaseDetailsBatchAsync(IEnumerable<PurchaseDetail> purchaseDetails)
        {
            try
            {
                var detailsList = purchaseDetails.ToList();

                // Validate all entries
                foreach (var detail in detailsList)
                {
                    if (detail.RemainingQty < 0)
                    {
                        throw new InvalidOperationException(
                            $"RemainingQty cannot be negative for PurchaseDetail {detail.PurchaseDetailId}");
                    }

                    if (detail.RemainingQty > detail.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"RemainingQty cannot exceed original Quantity for PurchaseDetail {detail.PurchaseDetailId}");
                    }
                }

                // Batch update
                _context.PurchaseDetails.UpdateRange(detailsList);

                //_logger.LogInformation(
                //    "Batch updated {Count} PurchaseDetails",
                //    detailsList.Count);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error in batch update of PurchaseDetails");
                throw;
            }
        }

        public async Task<IEnumerable<PurchaseDetail>> GetPurchaseDetailsForReturnFIFOAsync(int productId)
        {
            return await _context.PurchaseDetails
                .Where(pd => pd.ProductId == productId)
                .OrderBy(pd => pd.Purchase!.PurchaseDate)
                .ThenBy(pd => pd.PurchaseDetailId)
                .ToListAsync();
        }
    }
}
