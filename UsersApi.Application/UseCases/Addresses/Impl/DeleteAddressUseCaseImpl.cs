using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;

namespace UsersApi.Application.UseCases.Addresses.Impl;

public class DeleteAddressUseCaseImpl : IDeleteAddressUseCase
{
    private readonly IGetUserAddressPort _getUserAddressPort;
    private readonly IDeleteAddressPort _deleteAddressPort;

    public DeleteAddressUseCaseImpl(
        IGetUserAddressPort getUserAddressPort,
        IDeleteAddressPort deleteAddressPort)
    {
        _getUserAddressPort = getUserAddressPort;
        _deleteAddressPort = deleteAddressPort;
    }

    public async Task DeleteAddress(int id)
    {
        var existingAddress = await _getUserAddressPort.GetAddressById(id);

        if (existingAddress is null)
        {
            throw new AddressNotFoundException(
                $"No se encontró la dirección con ID {id}.");
        }

        await _deleteAddressPort.DeleteAddress(existingAddress);
    }
}