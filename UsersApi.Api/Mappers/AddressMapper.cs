using UsersApi.Api.DTOs.Requests.Addresses;
using UsersApi.Api.DTOs.Response;
using UsersApi.Application.Addresses.Commands;
using UsersApi.Domain.Entities;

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
    
    public UserAddressesDto ToUserAddressesDto(List<Address> addresses)
    {
        return new UserAddressesDto
        {
            Addresses = addresses.Select(address => new AddressDto
            {
                Id = address.Id,
                UserId = address.UserId,
                Street = address.Street,
                City = address.City,
                Country = address.Country,
                ZipCode = address.ZipCode
            }).ToList()
        };
    }
    
    public UpdateAddressCommand UpdateAddressToCommand(
        UpdateAddressRequestDto request,
        int id)
    {
        return new UpdateAddressCommand
        {
            Id = id,
            Street = request.Street,
            City = request.City,
            Country = request.Country,
            ZipCode = request.ZipCode
        };
    }
    
}