using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

namespace ProductConfigurator.Tests.Contract
{
    // A startup filter wraps the app's own pipeline, so a test can put middleware in front of it
    // without touching Program.cs. Here it adds the provider-state endpoint first.
    public class ProviderStateStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.UseMiddleware<ProviderStateMiddleware>();
            next(app);   // then everything Program.cs sets up
        };
    }
}
