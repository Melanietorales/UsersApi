using UsersApi.Domain.Entities;

namespace UsersApi.Infrastructure.Repository;

public interface IAddressRepository
{
    Task<int> CreateUserAddress(Address address);
}