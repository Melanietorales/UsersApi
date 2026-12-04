using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface IGetUserByIdPort
{
    Task<User?> GetUserById(int userId);
}