namespace ProductConfigurator.Api.Dtos
{
    public record ProductSummaryResponse(int Id, string Name, string Sku, decimal BasePrice)
    {
        public string Currency { get; init; } = "SEK";
    }

}
