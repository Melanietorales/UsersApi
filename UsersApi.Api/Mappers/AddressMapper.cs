using UsersApi.Api.DTOs.Requests.Addresses;
using UsersApi.Application.Addresses.Commands;

namespace UsersApi.Api.Mappers;

public class AddressMapper
{
    public CreateUserAddressCommand CreateUserAddressToCommand(CreateUserAddressRequestDto request, int userId)
    {
        return new CreateUserAddressCommand()
        {
            UserId = userId,
            Street = request.Street,
            City = request.City,
            State = request.State,
            ZipCode = request.ZipCode,
            Country = request.Country
        };
    }
}