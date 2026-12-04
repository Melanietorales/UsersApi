using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class CreateUserAddressAdapter : ICreateUserAddressPort
{
    private readonly IAddressRepository _addressRepository;
    
    public CreateUserAddressAdapter(IAddressRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public async Task<int> CreateUserAddress(Address address)
    {
        return await _addressRepository.CreateUserAddress(address);
    }
}