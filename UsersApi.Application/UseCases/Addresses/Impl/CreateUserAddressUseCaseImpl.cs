using FluentValidation;
using UsersApi.Application.Addresses.Commands;
using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Addresses.Impl;

public class CreateUserAddressUseCaseImpl : ICreateUserAddressUseCase
{
    private readonly ICreateUserAddressPort _createUserAddressPort;
    private readonly IGetUserByIdPort _userByIdPort;
    private readonly IValidator<CreateUserAddressCommand> _validator;

    public CreateUserAddressUseCaseImpl(
        ICreateUserAddressPort port, 
        IGetUserByIdPort userByIdPort, 
        IValidator<CreateUserAddressCommand> validator
        )
    {
        _createUserAddressPort = port;
        _userByIdPort = userByIdPort;
        _validator = validator;
    }

    public async Task<int> CreateUserAddress(CreateUserAddressCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);
        var existingUser = await _userByIdPort.GetUserById(command.UserId);
        if (existingUser is null)
        {
            throw new UserNotFoundException($"No se encontró el usuario con ID {command.UserId}.");
        }
        var address = new Address
        {
            Street = command.Street,
            City = command.City,
            Country = command.Country,
            ZipCode = command.ZipCode,
            UserId = existingUser.Id
        };
        return await _createUserAddressPort.CreateUserAddress(address);
    }
}