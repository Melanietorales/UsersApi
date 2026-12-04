using UsersApi.Api.DTOs.Requests.Users;
using UsersApi.Api.Filters;
using UsersApi.Api.Handlers.User;
using UsersApi.Api.Handlers.Users;

namespace UsersApi.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        
        var group = app.MapGroup("/users").WithTags("Users");
        group.AddEndpointFilter<ApikeyFilter>();
        
        group.MapPost("/", async (CreateUserRequestDto request, CreateUserHandler handler) =>
        {
            var userId = await handler.HandleAsync(request);
            return Results.Created($"/users/{userId}", userId);
        })
        .WithName("CreateUser")
        .WithSummary("Crear usuario")
        .WithDescription("Registra un nuevo usuario.")
        .Produces<int>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/", async (bool? isActive, GetUsersHandler handler) =>
        {
            var users = await handler.HandleAsync(isActive);
            return Results.Ok(users);
        })
        .WithName("GetUsers")
        .WithSummary("Obtener una lista de usuarios")
        .WithDescription("Obtiene todos los usuarios.")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/{id:int}", async (int id, GetUserByIdHandler handler) =>
        {
            var user = await handler.HandleAsync(id);
            return Results.Ok(user);
        })
        .WithName("GetUsersById")
        .WithSummary("Obtener un usuario")
        .WithDescription("Obtiene un usuario ubicado por id.")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized);

        group.MapPut("/{id:int}", async (
            int id,
            UpdateUserRequestDto request,
            UpdateUserHandler handler
        ) =>
        {
            var user = await handler.HandleAsync(id, request);
            return Results.Ok(user);
        })
        .WithName("PutUser")
        .WithSummary("Modificar un usuario")
        .WithDescription("Permite modificar el email, nombre y estado de un usuario.")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized);

        group.MapDelete("/{id:int}", async (int id, DeleteUserHandler handler) =>
            {
                await handler.HandleAsync(id);
                return Results.NoContent();
            }
        )
        .WithName("DeleteUser")
        .WithSummary("Eliminar un usuario")
        .WithDescription("Elimina un usuario por su id.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized);

        group.MapPost("/bulk", async (CreateUserBulkRequestDto request, CreateUserBulkHandler handler) =>
        {
            var response = await handler.Handle(request);
            return Results.Ok(response);
        })
        .WithName("CreateUserBulk")
        .WithSummary("Crear usuarios por lote")
        .WithDescription("Permite crear varios usuarios.")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized);

    }
}
