using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface IDeleteAddressPort
{
    Task DeleteAddress(Address address);
}