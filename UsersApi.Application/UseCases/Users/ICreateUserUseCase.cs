using UsersApi.Application.Users.Commands;

namespace UsersApi.Application.UseCases.Users;

public interface ICreateUserUseCase
{
    Task<int> CreateUserAsync( CreateUserCommand command);
}