using UsersApi.Api.Filters;
using UsersApi.Api.Handlers.Currencies;

namespace UsersApi.Api.Endpoints;

public static class CurrencyEndpoints
{
    public static void MapCurrencyEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/currencies")
            .WithTags("Currencies");
        group.AddEndpointFilter<ApikeyFilter>();

        group.MapGet("/", async (GetCurrenciesHandler handler) =>
            {
                var currencies = await handler.HandleAsync();

                return Results.Ok(currencies);
            })
            .WithName("GetCurrencies")
            .WithSummary("Listar monedas")
            .WithDescription("Obtiene todas las monedas disponibles.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);
    }
}