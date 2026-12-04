using FluentValidation;
using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;
using UsersApi.Application.Users.Commands;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Users.Impl;

public class UpdateUserUseCaseImpl : IUpdateUserUseCase
{
    private readonly IUpdateUserPort _updateUserPort;
    private readonly IGetUserByIdPort _getUserByIdPort;
    private readonly IValidator<UpdateUserCommand> _validator;
    
    public UpdateUserUseCaseImpl (IUpdateUserPort updateUserPort, IGetUserByIdPort byIdPort,  IValidator<UpdateUserCommand> validator)
    {
        _updateUserPort = updateUserPort;
        _getUserByIdPort = byIdPort;
        _validator = validator;
    }

    public async Task<User> UpdateUser(UpdateUserCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);
        var existingUser = await _getUserByIdPort.GetUserById(command.Id);
        if (existingUser is null)
        {
            throw new UserNotFoundException($"No se encontró el usuario con ID {command.Id}.");
        }
        var updateUser = new User
        {
            Id = existingUser.Id,
            Name = existingUser.Name,
            Email = existingUser.Email,
        };

        return await _updateUserPort.UpdateUser(updateUser);
    }
}