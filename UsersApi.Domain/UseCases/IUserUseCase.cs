using UsersApi.Domain.Entities;

namespace UsersApi.Domain.UseCases;

public interface IUserUseCase
{
    Task<int> CreateUserAsync( User user, string password);
}