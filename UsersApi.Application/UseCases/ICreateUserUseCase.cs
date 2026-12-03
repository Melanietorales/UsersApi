using UsersApi.Domain.Entities;

namespace UsersApi.Domain.UseCases;

public interface ICreateUserUseCase
{
    Task<int> CreateUserAsync( User user, string password);
}