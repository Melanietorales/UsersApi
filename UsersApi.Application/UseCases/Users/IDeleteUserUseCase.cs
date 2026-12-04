using UsersApi.Application.Users.Queries;

namespace  UsersApi.Application.UseCases.Users;

public interface IDeleteUserUseCase
{
    Task DeleteUserById(GetUserByIdQuery query);
}