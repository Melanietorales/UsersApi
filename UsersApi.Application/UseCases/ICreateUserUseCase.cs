using UsersApi.Application.Users.Commands;

namespace UsersApi.Domain.UseCases;

public interface ICreateUserUseCase
{
    Task<int> CreateUserAsync( CreateUserCommand command);
}