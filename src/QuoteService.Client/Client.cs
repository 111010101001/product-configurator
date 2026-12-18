using System.Net;
using System.Net.Http.Json;

namespace QuoteService.Client;

public record ProductSummary(int Id, string Name, decimal BasePrice);
public record ProductDetails(int Id, string Name, decimal BasePrice, IReadOnlyList<OptionGroup> OptionGroups);
public record OptionGroup(string Name, IReadOnlyList<Option> Options);
public record Option(int Id, string Code, decimal PriceDelta);

public class ProductCatalogClient(HttpClient http)
{
    public async Task<IReadOnlyList<ProductSummary>> GetProductsAsync(CancellationToken ct = default)
        => await http.GetFromJsonAsync<List<ProductSummary>>("/api/v1/products", ct) ?? [];

    public async Task<ProductDetails?> GetProductAsync(int id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"/api/v1/products/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDetails>(ct);
    }
}