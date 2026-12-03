using UsersApi.Api.DTOs.Requests.Users;
using UsersApi.Api.Handlers;

namespace UsersApi.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        
        var group = app.MapGroup("/users").WithTags("Users");
        
        group.MapPost("/", async (CreateUserRequestDto request, CreateUserHandler handler) =>
        {
            var userId = await handler.HandleAsync(request);
            return Results.Created($"/users/{userId}", userId);
        });

        group.MapGet("/", async (bool? isActive, GetUsersHandler handler) =>
        {
            var users = await handler.HandleAsync(isActive);
            return Results.Ok(users);
        });

        group.MapGet("/{id:int}", async (int id, GetUserByIdHandler handler) =>
        {
            var user = await handler.HandleAsync(id);
            return Results.Ok(user);
        });

        group.MapPut("/{id:int}", async (
            int id,
            UpdateUserRequestDto request,
            UpdateUserHandler handler
        ) =>
        {
            var user = await handler.HandleAsync(id, request);
            return Results.Ok(user);
        });

        group.MapDelete("/{id:int}", async (int id, DeleteUserHandler handler) =>
            {
                await handler.HandleAsync(id);
                return Results.NoContent();
            }
        );

        group.MapPost("/bulk", async (CreateUserBulkRequestDto request, CreateUserBulkHandler handler) =>
        {
            var users = await handler.CreateUserBulk(request);
            return Results.Ok(users);
        });

    }
}
