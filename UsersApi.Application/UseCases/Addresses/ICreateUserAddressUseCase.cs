using UsersApi.Application.Addresses.Commands;

namespace UsersApi.Application.UseCases.Addresses;

public interface ICreateUserAddressUseCase
{
    Task<int> CreateUserAddress(CreateUserAddressCommand command);
}