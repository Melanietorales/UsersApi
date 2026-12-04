using UsersApi.Domain.Entities;

namespace UsersApi.Infrastructure.Repository;

public interface IAddressRepository
{
    Task<int> CreateUserAddress(Address address);
    
    Task<List<Address>> GetUserAddresses(int userId);

    Task<Address?> GetAddressById(int addressId);

    Task UpdateAddress(Address address);
    
    Task DeleteAddress(Address address);
}