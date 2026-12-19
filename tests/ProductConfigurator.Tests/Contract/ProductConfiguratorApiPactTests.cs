using PactNet;
using PactNet.Output.Xunit;
using PactNet.Verifier;
using Xunit.Abstractions;

namespace ProductConfigurator.Tests.Contract
{
    // The API side of the contract: replays every interaction in QuoteService's pact against the real API
    public class ProductConfiguratorApiPactTests(ITestOutputHelper output)
    {
        [Fact]
        public void Api_honours_the_QuoteService_pact()
        {
            using var factory = new PactApiFactory();
            factory.StartServer();
            var apiUri = factory.ClientOptions.BaseAddress;   // the real address, http://127.0.0.1:<port>

            // Tests run from bin/Debug/net10.0, so the repo root is five folders up
            var pactFile = new FileInfo(Path.Combine(AppContext.BaseDirectory,
                "..", "..", "..", "..", "..", "pacts", "QuoteService-ProductConfiguratorApi.json"));

            using var verifier = new PactVerifier("ProductConfiguratorApi", new PactVerifierConfig
            {
                Outputters = [new XunitOutput(output)],
                LogLevel = PactLogLevel.Information
            });

            // Throws if any interaction fails; the test output says which one and why
            verifier
                .WithHttpEndpoint(apiUri)
                .WithFileSource(pactFile)
                .WithProviderStateUrl(new Uri(apiUri, "/provider-states"))
                .Verify();
        }
    }
}
