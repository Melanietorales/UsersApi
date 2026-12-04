using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface IUserListPort
{
    Task<List<User>> GetUsers(bool? isValid);
}