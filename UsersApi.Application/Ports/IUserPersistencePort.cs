using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface IUserPersistencePort
{
    Task<int> SaveAsync(User user);
}