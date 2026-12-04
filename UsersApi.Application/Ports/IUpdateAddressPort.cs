using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface IUpdateAddressPort
{
    Task UpdateAddress(Address address);
}