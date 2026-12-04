using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class UpdateUserAddressAdapter : IUpdateAddressPort
{
    private readonly IAddressRepository _addressRepository;
    
    public UpdateUserAddressAdapter(IAddressRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public async Task UpdateAddress(Address address)
    {
        await _addressRepository.UpdateAddress(address);
    }
}