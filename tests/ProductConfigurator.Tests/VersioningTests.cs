using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using Azure;
using Microsoft.AspNetCore.Mvc.Testing;
using ProductConfigurator.Api.Dtos;

namespace ProductConfigurator.Tests
{
    [CollectionDefinition("Api")]
    [Collection("Api")]
    public class VersioningTests(ApiFactory factory)
    {
        [Fact]
        public async Task Old_is_v1()
        {
            var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
            var old = await client.GetFromJsonAsync<List<ProductSummaryResponse>>("/api/products");
            var v1 = await client.GetFromJsonAsync<List<ProductSummaryResponse>>("/api/v1/products");
            Assert.Equal(old, v1);
        }

        [Fact]
        public async Task Deprecated_headers_for_v1()
        {
            var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
            var response = await client.GetAsync("/api/v1/products");
            Assert.Equal("1.0", Assert.Single(response.Headers.GetValues("api-deprecated-versions")));
            Assert.Equal("2.0", Assert.Single(response.Headers.GetValues("api-supported-versions")));
            Assert.True(response.Headers.Contains("Sunset"));
        }
    }
}
