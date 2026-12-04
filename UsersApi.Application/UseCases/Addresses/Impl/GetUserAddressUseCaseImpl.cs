using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Addresses.Impl;

public class GetUserAddressUseCaseImpl : IGetUserAddressUseCase
{
    private readonly IGetUserByIdPort _userByIdPort;
    private readonly IGetUserAddressPort _getUserAddressPort;

    public GetUserAddressUseCaseImpl(
        IGetUserByIdPort userByIdPort, 
        IGetUserAddressPort  getUserAddressPort
    )
    {
        _userByIdPort = userByIdPort;
        _getUserAddressPort = getUserAddressPort;
    }

    public async Task<List<Address>> GetUserAddresses(int userId)
    {
        var existingUser = await _userByIdPort.GetUserById(userId);
        if (existingUser is null)
        {
            throw new UserNotFoundException($"No se encontró el usuario con ID {userId}.");
        }
        return await _getUserAddressPort.GetUserAddresses(userId);
    }
}