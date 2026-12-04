using UsersApi.Api.DTOs.Requests.Currencies;
using UsersApi.Api.DTOs.Response;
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
        
        group.MapPost("/", async (
                CreateCurrencyRequestDto requestDto,
                CreateCurrencyHandler handler) =>
            {
                await handler.HandleAsync(requestDto);

                return Results.Created();
            })
            .WithName("CreateCurrency")
            .WithSummary("Crear moneda")
            .WithDescription("Registra una nueva moneda.")
            .Produces(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status401Unauthorized);
        
        group.MapPost("/convert", async (
                ConvertCurrencyRequestDto requestDto,
                ConvertCurrencyHandler handler) =>
            {
                var result = await handler.HandleAsync(requestDto);
                return Results.Ok(result);
            })
            .WithName("ConvertCurrency")
            .WithSummary("Convertir divisas")
            .WithDescription("Convierte un importe de una moneda a otra utilizando sus tasas respecto a la moneda base.")
            .Produces<ConvertCurrencyResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);   
    }
    
}