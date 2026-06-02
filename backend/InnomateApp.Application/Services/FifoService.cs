using InnomateApp.Application.DTOs;
using InnomateApp.Application.Interfaces;
using InnomateApp.Application.Interfaces.Services;
using InnomateApp.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace InnomateApp.Application.Services
{
    public class FifoService : IFifoService
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<FifoService> _logger;

        public FifoService(IUnitOfWork uow, ILogger<FifoService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task<FIFOSaleResultDto> ProcessSaleWithFIFOAsync(
            int productId,
            decimal quantity,
            int saleDetailId,
            string reference,
            string notes)
        {
            var result = new FIFOSaleResultDto
            {
                ProductId = productId,
                QuantitySold = quantity,
                LayersUsed = new List<FIFOLayerDto>()
            };

            try
            {
                var product = await _uow.Products.GetByIdAsync(productId);
                if (product == null)
                {
                    result.Success = false;
                    result.Message = $"Product {productId} not found";
                    return result;
                }

                var tenantId = product.TenantId;
                var batches = await _uow.Stock.GetAvailableBatchesForProductAsync(productId);
                decimal totalCost = 0;

                if (batches.Any())
                {
                    var totalAvailable = batches.Sum(b => b.RemainingQty);
                    if (totalAvailable < quantity)
                    {
                        result.Success = false;
                        result.Message = $"Insufficient stock. Available: {totalAvailable}, Requested: {quantity}";
                        return result;
                    }

                    decimal remainingQty = quantity;

                    foreach (var batch in batches.OrderBy(b => b.Purchase!.PurchaseDate))
                    {
                        if (remainingQty <= 0) break;

                        var qtyToUse = Math.Min(batch.RemainingQty, remainingQty);
                        var layerCost = qtyToUse * batch.UnitCost;

                        result.LayersUsed.Add(new FIFOLayerDto
                        {
                            PurchaseDetailId = batch.PurchaseDetailId,
                            QuantityUsed = qtyToUse,
                            UnitCost = batch.UnitCost,
                            TotalCost = layerCost
                        });

                        totalCost += layerCost;
                        remainingQty -= qtyToUse;

                        batch.RemainingQty -= qtyToUse;
                        if (tenantId > 0 && batch.TenantId == 0)
                        {
                            batch.SetTenantId(tenantId);
                        }
                        await _uow.Stock.UpdatePurchaseDetailAsync(batch);

                        var saleDetailBatch = SaleDetailBatch.Create(
                            tenantId,
                            saleDetailId,
                            batch.PurchaseDetailId,
                            qtyToUse,
                            batch.UnitCost);
                        await _uow.Sales.AddSaleDetailBatchAsync(saleDetailBatch);
                    }
                }
                else
                {
                    var summary = await _uow.Stock.GetStockSummaryByProductIdIgnoreTenantAsync(productId);
                    if (summary == null || summary.Balance < quantity)
                    {
                        result.Success = false;
                        result.Message = summary == null
                            ? "No stock summary found for this product"
                            : $"Insufficient stock. Available: {summary.Balance}, Requested: {quantity}";
                        return result;
                    }

                    totalCost = quantity * summary.AverageCost;
                    _logger.LogWarning(
                        "No FIFO batches for product {ProductId}; deducting from stock summary only",
                        productId);
                }

                var unitCost = quantity > 0 ? totalCost / quantity : 0;
                var transaction = StockTransaction.Create(
                    tenantId,
                    productId,
                    'S',
                    saleDetailId,
                    saleDetailId,
                    quantity,
                    unitCost,
                    reference,
                    notes);
                transaction.Quantity = -quantity;
                transaction.TotalCost = totalCost;

                await _uow.Stock.AddStockTransactionAsync(transaction);
                await _uow.Stock.ApplyStockOutAsync(productId, quantity);

                result.Success = true;
                result.TotalCost = totalCost;
                result.AverageCost = unitCost;
                result.Message = "Sale stock processed successfully";
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing FIFO for product {ProductId}", productId);
                result.Success = false;
                result.Message = $"Error: {ex.Message}";
                return result;
            }
        }
    }
}
