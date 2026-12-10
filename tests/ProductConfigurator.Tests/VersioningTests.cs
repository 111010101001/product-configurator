using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ProductConfigurator.Tests
{
    public class VersioningTests(ApiFactory factory) : IClassFixture<ApiFactory>
    {
        public async Task Old_is_v1()
        {
            var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
            var productsOld = await client.GetAsync("/api/products");
            var productsV1 = await client.GetAsync("/api/v1/products");
            Assert.Equal(productsOld, productsV1);
        }

        public async Task Depricated_headers_for_v1()
        {
            var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
            var productsV1 = await client.GetAsync("/api/v1/products");
            Assert.True(productsV1.Headers.Contains("api-deprecated-versions: 1.0"));
            Assert.True(productsV1.Headers.Contains("api-supported-versions: 2.0"));
        }
    }
}
