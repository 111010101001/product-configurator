using System.Net;
using PactNet;
using PactNet.Matchers;
using PactNet.Output.Xunit;
using Xunit.Abstractions;

namespace QuoteService.Client.PactTests;

public class ProductCatalogClientPactTests
{
    private readonly IPactBuilderV4 pact;

    public ProductCatalogClientPactTests(ITestOutputHelper output)
    {
        pact = Pact.V4("QuoteService", "ProductConfiguratorApi", new PactConfig
        {
            PactDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "pacts"),
            Outputters = [new XunitOutput(output)]
        }).WithHttpInteractions();
    }

    [Fact]
    public async Task GetProducts_returns_the_product_list()
    {
        pact.UponReceiving("a request for all products")
            .Given("products exist")
            .WithRequest(HttpMethod.Get, "/api/v1/products")
            .WillRespond()
            .WithStatus(HttpStatusCode.OK)
            .WithJsonBody(Match.MinType(new
            {
                id = Match.Integer(1),
                name = Match.Type("City Bike"),
                basePrice = Match.Number(8990.00m)
            }, 1));

        await pact.VerifyAsync(async ctx =>
        {
            var client = new ProductCatalogClient(new HttpClient { BaseAddress = ctx.MockServerUri });

            var products = await client.GetProductsAsync();

            var product = Assert.Single(products);
            Assert.Equal("City Bike", product.Name);
            Assert.Equal(8990.00m, product.BasePrice);
        });
    }
}