namespace ProductConfigurator.Api.Dtos
{
    public record ProductSummaryResponse(int Id, string Name, string Sku, decimal BasePrice, string currency="");

}
