using UsersApi.Domain.Entities;

namespace UsersApi.Infrastructure.Repository;

public interface IUserRepository
{
    Task<int> SaveAsync (User user);
    
    Task<List<User>> GetUsers (bool? isActive);
    
    Task<User?> GetUserById (int userId);
    
    Task<User> UpdateUser (User user);

    Task DeleteUserById(int id);
}