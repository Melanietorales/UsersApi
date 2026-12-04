using FluentValidation;
using UsersApi.Application.Addresses.Commands;
using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;

namespace UsersApi.Application.UseCases.Addresses.Impl;

public class UpdateUserAddressUseCaseImpl : IUpdateUserAddressUseCase
{
    private readonly IUpdateAddressPort _updateAddressPort;
    private readonly IGetUserAddressPort _getUserAddressPort;
    private readonly IValidator<UpdateAddressCommand> _validator;

    public UpdateUserAddressUseCaseImpl(
        IUpdateAddressPort port, 
        IGetUserAddressPort userByIdPort, 
        IValidator<UpdateAddressCommand> validator
    )
    {
        _updateAddressPort = port;
        _getUserAddressPort = userByIdPort;
        _validator = validator;
    }

    public async Task UpdateUserAddress(UpdateAddressCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);
        var existingAddress = await _getUserAddressPort.GetAddressById(command.Id);
        if (existingAddress is null)
        {
            throw new AddressNotFoundException($"No se encontró la dirección con ID {command.Id}.");
        }
        existingAddress.Street = command.Street;
        existingAddress.City = command.City;
        existingAddress.Country = command.Country;
        existingAddress.ZipCode = command.ZipCode;
        
        await _updateAddressPort.UpdateAddress(existingAddress);
    }
}