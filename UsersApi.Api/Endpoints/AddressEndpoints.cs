using UsersApi.Api.DTOs.Requests.Addresses;
using UsersApi.Api.Filters;
using UsersApi.Api.Handlers.Address;

namespace UsersApi.Api.Endpoints;

public static class AddressEndpoints
{
    public static void MapAddressEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/users/{userId:int}/addresses")
            .WithTags("Addresses");

        group.AddEndpointFilter<ApikeyFilter>();
        
        
        group.MapPost("/", async (int userId, CreateUserAddressRequestDto requestDto, CreateUserAddressHandler handler) =>
        {
            var result = await handler.HandleAsync(requestDto, userId);
            return Results.Created($"/users/{userId}/addresses", result);
        })
        .WithName("CreateUserAddress")
        .WithSummary("Crear direccion para el usuario")
        .WithDescription("Registra una nueva direccion para un usuario por su id.")
        .Produces<int>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized);
        
        group.MapGet("/", async (int userId, GetUserAddressHandler handler) =>
            {
                var result = await handler.HandleAsync(userId);
                return Results.Ok(result);
            })
            .WithName("GetUserAddresses")
            .WithSummary("Lista de direcciones del usuario")
            .WithDescription("lista direcciones del usuario por su id.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
        
        var addressGroup = app.MapGroup("/addresses")
            .WithTags("Addresses");

        addressGroup.AddEndpointFilter<ApikeyFilter>();
        
        addressGroup.MapPut("/{id:int}", async (
                int id,
                UpdateAddressRequestDto requestDto,
                UpdateAddressHandler handler) =>
            {
                await handler.HandleAsync(requestDto, id);
                return Results.NoContent();
            })
            .WithName("UpdateAddress")
            .WithSummary("Modificar dirección")
            .WithDescription("Actualiza una dirección por su ID.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
        
        addressGroup.MapDelete("/{id:int}", async (
                int id,
                DeleteAddressHandler handler) =>
            {
                await handler.HandleAsync(id);
                return Results.NoContent();
            })
            .WithName("DeleteAddress")
            .WithSummary("Eliminar dirección")
            .WithDescription("Elimina una dirección por su ID.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
    }
    
}