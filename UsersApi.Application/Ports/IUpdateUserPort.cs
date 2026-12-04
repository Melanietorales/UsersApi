using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface IUpdateUserPort
{
    Task<User> UpdateUser (User user);
}