using UsersApi.Api.DTOs.Requests.Users;
using UsersApi.Api.Handlers;

namespace UsersApi.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        app.MapPost("/users", async (CreateUserRequestDto request, CreateUserHandler handler) =>
        {
            var userId = await handler.HandleAsync(request);
            return Results.Created($"/users/{userId}", userId);
        });
    }
}