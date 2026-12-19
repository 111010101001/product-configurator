using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductConfigurator.Api.Data;

namespace ProductConfigurator.Tests.Contract
{
    // Runs the real API on a real port (Kestrel), because Pact's verifier sends real HTTP requests.
    // Its own database, so it never touches the "Api" collection's database and can run at the same time.
    public class PactApiFactory : WebApplicationFactory<Program>
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=ProductConfigurator_PactTests;Trusted_Connection=True";

        public PactApiFactory()
        {
            // A fresh database with the current schema. The app seeds it when it starts (Development).
            var options = new DbContextOptionsBuilder<ConfiguratorDbContext>().UseSqlServer(ConnectionString).Options;
            using var db = new ConfiguratorDbContext(options);
            db.Database.EnsureDeleted();
            db.Database.Migrate();

            // Port 0 = any free port on 127.0.0.1. Must be called before the server starts.
            UseKestrel(0);
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ConnectionStrings:Default", ConnectionString);

            // Adds the test-only /provider-states endpoint in front of the app's own pipeline
            builder.ConfigureServices(services =>
                services.AddTransient<IStartupFilter, ProviderStateStartupFilter>());
        }
    }
}
