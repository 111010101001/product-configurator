using Azure.Core;
using Microsoft.EntityFrameworkCore;
using ProductConfigurator.Api.Data;
using ProductConfigurator.Api.Domain;
using ProductConfigurator.Api.Dtos;

namespace ProductConfigurator.Api.Services
{
    public partial class ProductService
    {
        private readonly ConfiguratorDbContext configuratorDbContext;
        private readonly ILogger<ProductService> logger;
        public ProductService(ConfiguratorDbContext configuratorDbContext, ILogger<ProductService> logger)
        {
            this.configuratorDbContext = configuratorDbContext;
            this.logger = logger;
        }

        public async Task<IReadOnlyList<ProductSummaryResponse>> GetAllAsync(CancellationToken ct)
        {
            return await configuratorDbContext.Products
                .OrderBy(x => x.Name)
                .Select(x => new ProductSummaryResponse(x.Id,x.Name,x.Sku,x.BasePrice))
                .ToListAsync(ct);
        }

        public async Task<PagedResponse<ProductSummaryResponse>> GetPageAsync(int page, int pageSize, CancellationToken ct)
        {
            IQueryable<Product> query = configuratorDbContext.Products;

            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new ProductSummaryResponse(x.Id, x.Name, x.Sku, x.BasePrice))
                .ToListAsync(ct);

            return new PagedResponse<ProductSummaryResponse>(items, page, pageSize, totalCount);
        }

        public async Task<ProductDetailsResponse?> GetByIdAsync(int id, CancellationToken ct) 
        {
            var product = await configuratorDbContext.Products
                .Where(x => x.Id == id)
                .Select(x => new ProductDetailsResponse(
                    x.Id, 
                    x.Name, 
                    x.Sku, 
                    x.BasePrice, 
                    x.OptionGroups
                        .OrderBy(g => g.Id)
                        .Select(g => new OptionGroupResponse( 
                            g.Id, 
                            g.Name, 
                            g.Mode,
                            g.ConfigurationOptions
                                .OrderBy(c => c.Id)
                                .Select(c => new OptionResponse(c.Id, c.Code, c.Name, c.PriceDelta))
                                .ToList())).ToList(), 
                    x.CompatibilityRules.OrderBy(c => c.Id)
                    .Select(r => new RuleResponse(r.Id, r.RuleType, r.SourceOptionId, r.TargetOptionId)).ToList()))
                .AsSplitQuery().FirstOrDefaultAsync(ct);

            if (product is null) 
            {
                LogProductNotFound(id);
            }
            return product;
        }
        public async Task<ProductDetailsResponse> CreateAsync(ProductRequest request, CancellationToken ct)
        {
            // check if product exists
            if (await configuratorDbContext.Products.AnyAsync(r => r.Sku == request.Sku, ct))
            {
                LogSkuInUse(request.Sku);
                throw new ConflictException($"SKU '{request.Sku}' is already in use.");
            }

            var product = new Product()
            {
                Name = request.Name,
                Sku = request.Sku,
                BasePrice = request.BasePrice,
            };
            configuratorDbContext.Add(product);
            await configuratorDbContext.SaveChangesAsync(ct);

            return new ProductDetailsResponse(product.Id, product.Name, product.Sku, product.BasePrice, [], []);
        }

        public async Task<bool> UpdateAsync(int id, ProductRequest request, CancellationToken ct)
        {
            var product = await configuratorDbContext.FindAsync<Product>([id], ct);
            if (product is null)
            {
                LogProductNotFound(id);
                return false;
            }
            if (await configuratorDbContext.Products.AnyAsync(p => p.Sku == request.Sku && p.Id != id, ct))
            {
                LogSkuInUse(request.Sku);
                throw new ConflictException($"SKU '{request.Sku}' is already in use.");
            }
            product.Name = request.Name;
            product.Sku = request.Sku;
            product.BasePrice = request.BasePrice;
            await configuratorDbContext.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            // any saved configuration references the product, throw a ConflictException
            bool configs = await configuratorDbContext.SavedConfigurations.AnyAsync(x => x.ProductId == id, ct);
            if (configs)
            {
                throw new ConflictException($"Product {id} has saved configurations and can't be deleted.");
            }
            var deleted = await configuratorDbContext.Products.Where(p => p.Id == id).ExecuteDeleteAsync(ct);
            return deleted > 0;
        }

        [LoggerMessage(Level = LogLevel.Information, Message = "Product {ProductId} not found")]
        private partial void LogProductNotFound(int productId);
        [LoggerMessage(Level = LogLevel.Information, Message = "SKU '{Sku}' is already in use.")]
        private partial void LogSkuInUse(string sku);
    }


}
