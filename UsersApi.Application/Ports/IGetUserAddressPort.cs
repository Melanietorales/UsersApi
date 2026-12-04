using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface IGetUserAddressPort
{
    Task<List<Address>> GetUserAddresses(int userId);
    
    Task<Address?> GetAddressById(int addressId);
}