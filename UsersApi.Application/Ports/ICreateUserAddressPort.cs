using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface ICreateUserAddressPort
{
    Task<int> CreateUserAddress (Address address);
}