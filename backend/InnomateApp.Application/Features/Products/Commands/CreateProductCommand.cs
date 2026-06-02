using AutoMapper;
using InnomateApp.Application.Common;
using InnomateApp.Application.DTOs;
using InnomateApp.Application.Interfaces;
using InnomateApp.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InnomateApp.Application.Features.Products.Commands
{
    public class CreateProductCommand : IRequest<Result<ProductDto>>
    {
        public CreateProductDto CreateDto { get; set; } = null!;
    }

    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly ITenantProvider _tenantProvider;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateProductCommandHandler> _logger;

        public CreateProductCommandHandler(
            IUnitOfWork uow,
            ITenantProvider tenantProvider,
            IMapper mapper,
            ILogger<CreateProductCommandHandler> logger)
        {
            _uow = uow;
            _tenantProvider = tenantProvider;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var dto = request.CreateDto;

            await using var transaction = await _uow.BeginTransactionAsync();
            try
            {
                if (!string.IsNullOrWhiteSpace(dto.SKU) && await _uow.Products.ProductSkuExistsAsync(dto.SKU))
                {
                    return Result<ProductDto>.Failure($"A product with SKU '{dto.SKU}' already exists.");
                }

                var tenantId = _tenantProvider.GetTenantId();
                var product = _mapper.Map<Product>(dto);

                await _uow.Products.AddAsync(product);
                await _uow.SaveChangesAsync(cancellationToken);

                var stock = StockSummary.Create(tenantId, product.ProductId);
                var initialQty = dto.InitialStockQuantity ?? 0;
                if (initialQty > 0)
                {
                    var unitCost = dto.InitialUnitCost ?? dto.DefaultSalePrice;
                    stock.UpdateStock(initialQty, unitCost, isAddition: true);

                    var stockTxn = StockTransaction.Create(
                        tenantId,
                        product.ProductId,
                        'A',
                        product.ProductId,
                        product.ProductId,
                        initialQty,
                        unitCost,
                        "PRODUCT-CREATE",
                        "Opening stock on product creation");

                    await _uow.Stock.AddStockTransactionAsync(stockTxn);
                }

                await _uow.Stock.AddAsync(stock);
                await _uow.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync();

                var created = await _uow.Products.GetProductWithStockInfoAsync(product.ProductId);
                if (created == null)
                {
                    return Result<ProductDto>.Failure("Product was created but could not be loaded.");
                }

                _logger.LogInformation("Product created: {ProductId} {Name}", created.ProductId, created.Name);
                return Result<ProductDto>.Success(_mapper.Map<ProductDto>(created));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Failed to create product {Name}", dto.Name);
                return Result<ProductDto>.Failure("An unexpected error occurred while creating the product.");
            }
        }
    }
}
