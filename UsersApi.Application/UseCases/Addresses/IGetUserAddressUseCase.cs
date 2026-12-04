using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Addresses;

public interface IGetUserAddressUseCase
{
    Task<List<Address>> GetUserAddresses(int userId);
}