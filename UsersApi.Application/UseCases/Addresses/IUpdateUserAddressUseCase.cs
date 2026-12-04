using UsersApi.Application.Addresses.Commands;

namespace UsersApi.Application.UseCases.Addresses;

public interface IUpdateUserAddressUseCase
{
    Task UpdateUserAddress(UpdateAddressCommand command);
}