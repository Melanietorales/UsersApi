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
            var users = await handler.HandleAsync(requestDto, userId);
            return Results.Created($"/users/{userId}/addresses", users);
        })
        .WithName("CreateUserAddress")
        .WithSummary("Crear direccion para el usuario")
        .WithDescription("Registra una nueva direccion para un usuario por su id.")
        .Produces<int>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized);
    }
}