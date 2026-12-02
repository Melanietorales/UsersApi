using UsersApi.Domain.Entities;

namespace UsersApi.Infrastructure.Repository;

public interface IUserRepository
{
    Task<int> SaveAsync (User user);
}