using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class GetUserAddressAdapter : IGetUserAddressPort
{
    private readonly IAddressRepository _addressRepository;
    
    public GetUserAddressAdapter(IAddressRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public async Task<List<Address>> GetUserAddresses(int userId)
    {
        return await _addressRepository.GetUserAddresses(userId);
    }

    public async Task<Address?> GetAddressById(int addressId)
    {
        return await _addressRepository.GetAddressById(addressId);
    }
}