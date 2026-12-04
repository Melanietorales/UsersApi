using UsersApi.Api.DTOs.Requests.Addresses;
using UsersApi.Api.Mappers;
using UsersApi.Application.UseCases.Addresses;

namespace UsersApi.Api.Handlers.Address;

public class CreateUserAddressHandler
{
    private readonly ICreateUserAddressUseCase _useCase;
    private readonly AddressMapper _mapper;

    public CreateUserAddressHandler(ICreateUserAddressUseCase useCase, AddressMapper  mapper)
    {
        _useCase = useCase;
        _mapper = mapper;
    }

    public async Task<int> HandleAsync (CreateUserAddressRequestDto request, int userId)
    {
        var command = _mapper.CreateUserAddressToCommand(request, userId);
        return await _useCase.CreateUserAddress(command);
    }
}