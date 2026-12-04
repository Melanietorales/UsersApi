using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class DeleteAddressAdapter : IDeleteAddressPort
{
    private readonly IAddressRepository _addressRepository;

    public DeleteAddressAdapter(IAddressRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public async Task DeleteAddress(Address address)
    {
        await _addressRepository.DeleteAddress(address);
    }
}