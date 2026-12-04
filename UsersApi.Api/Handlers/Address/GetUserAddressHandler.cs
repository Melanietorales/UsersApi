using UsersApi.Api.DTOs.Response;
using UsersApi.Api.Mappers;
using UsersApi.Application.UseCases.Addresses;

namespace UsersApi.Api.Handlers.Address;

public class GetUserAddressHandler
{
    private readonly IGetUserAddressUseCase _useCase;
    private readonly AddressMapper _mapper;

    public GetUserAddressHandler(IGetUserAddressUseCase useCase, AddressMapper  mapper)
    {
        _useCase = useCase;
        _mapper = mapper;
    }

    public async Task<UserAddressesDto> HandleAsync (int userId)
    {
        var userAddresses = await _useCase.GetUserAddresses(userId);
        return _mapper.ToUserAddressesDto(userAddresses);
    }
}