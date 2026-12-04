using UsersApi.Application.UseCases.Users;
using UsersApi.Application.Users.Queries;

namespace UsersApi.Api.Handlers.Users;

public class DeleteUserHandler
{
    private readonly IDeleteUserUseCase _useCase;

    public DeleteUserHandler (IDeleteUserUseCase useCase)
    {
        _useCase = useCase;
    }

    public async Task HandleAsync(int id)
    {
        var query = new GetUserByIdQuery(id);
        await _useCase.DeleteUserById(query);
    }
}