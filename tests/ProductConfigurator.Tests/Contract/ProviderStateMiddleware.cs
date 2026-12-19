using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ProductConfigurator.Api.Data;

namespace ProductConfigurator.Tests.Contract
{
    // What the verifier posts before each interaction, e.g. { "state": "products exist", "params": {} }
    public record ProviderStateRequest(string State, Dictionary<string, JsonElement>? Params);

    // Test-only endpoint: POST /provider-states sets up the data an interaction's Given() asks for.
    // Every other request goes on to the real app unchanged.
    public class ProviderStateMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context, ConfiguratorDbContext db)
        {
            if (context.Request.Path != "/provider-states" || !HttpMethods.IsPost(context.Request.Method))
            {
                await next(context);
                return;
            }

            var request = await context.Request.ReadFromJsonAsync<ProviderStateRequest>();

            switch (request?.State)
            {
                case "products exist":
                    // The app seeds a fresh database at startup, so this only checks that the seed is there
                    if (!await db.Products.AnyAsync())
                    {
                        await Fail(context, "State 'products exist': the database has no products.");
                        return;
                    }
                    break;
                case "product 999 does not exist":
                    // The app seeds a fresh database at startup, so this only checks that the seed is there
                    if (await db.Products.AnyAsync(p => p.Id == 999))
                    {
                        await Fail(context, "State 'product 999 does not exist': product 999 is in the database.");
                        return;
                    }
                    break;
                case "product 1 exists":
                    // The app seeds a fresh database at startup, so this only checks that the seed is there
                    if (!await db.Products.AnyAsync(p => p.Id == 1))
                    {
                        await Fail(context, "State 'product 1 exists': product 1 is not in the database.");
                        return;
                    }
                    break;


                default:
                    // A typo in a Given() is a bad request; 4xx isn't retried, so it fails at once
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsync($"Unknown provider state: '{request?.State}'");
                    return;
            }

            context.Response.StatusCode = StatusCodes.Status200OK;
        }

        private static async Task Fail(HttpContext context, string message)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync(message);
        }
    }
}
