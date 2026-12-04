using UsersApi.Api.DTOs.Requests.Addresses;
using UsersApi.Api.Mappers;
using UsersApi.Application.UseCases.Addresses;

namespace UsersApi.Api.Handlers.Address;

public class UpdateAddressHandler
{
    private readonly IUpdateUserAddressUseCase _useCase;
    private readonly AddressMapper _mapper;

    public UpdateAddressHandler(IUpdateUserAddressUseCase useCase, AddressMapper  mapper)
    {
        _useCase = useCase;
        _mapper = mapper;
    }

    public async Task HandleAsync (UpdateAddressRequestDto request, int id)
    {
        var command = _mapper.UpdateAddressToCommand(request, id);
        await _useCase.UpdateUserAddress(command);
    }
}