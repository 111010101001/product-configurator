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

    [Fact]
    public async Task Products_999_does_not_exist()
    {
        pact.UponReceiving("a request for product 999")
            .Given("product 999 does not exist")
            .WithRequest(HttpMethod.Get, "/api/v1/products/999")
            .WillRespond()
            .WithStatus(HttpStatusCode.NotFound);

        await pact.VerifyAsync(async ctx =>
        {
            var client = new ProductCatalogClient(new HttpClient { BaseAddress = ctx.MockServerUri });

            var product = await client.GetProductAsync(999);

            Assert.Null(product);
        });
    }

    [Fact]
    public async Task GetProduct_returns_the_product_with_its_options()
    {
        pact.UponReceiving("a request for product 1")
            .Given("product 1 exists")
            .WithRequest(HttpMethod.Get, "/api/v1/products/1")
            .WillRespond()
            .WithStatus(HttpStatusCode.OK)
            .WithJsonBody(new
            {
                id = Match.Integer(1),
                name = Match.Type("City Bike"),
                basePrice = Match.Number(8990.00m),
                optionGroups = Match.MinType(new
                {
                    name = Match.Type("Frame size"),
                    options = Match.MinType(new
                    {
                        id = Match.Integer(1),
                        code = Match.Type("M"),
                        priceDelta = Match.Number(200.00m)
                    }, 1)
                }, 1)
            });

        await pact.VerifyAsync(async ctx =>
        {
            var client = new ProductCatalogClient(new HttpClient { BaseAddress = ctx.MockServerUri });

            var product = await client.GetProductAsync(1);

            Assert.NotNull(product);
            Assert.Equal("City Bike", product.Name);
            var group = Assert.Single(product.OptionGroups);
            var option = Assert.Single(group.Options);
            Assert.Equal("M", option.Code);
            Assert.Equal(200.00m, option.PriceDelta);
        });
    }
}