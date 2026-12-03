using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;
using UsersApi.Application.Users.Commands;
using UsersApi.Domain.Entities;
using UsersApi.Domain.UseCases;

namespace UsersApi.Application.UseCases.Impl;

public class UpdateUserUseCaseImpl : IUpdateUserUseCase
{
    private readonly IUpdateUserPort _updateUserPort;
    private readonly IGetUserByIdPort _getUserByIdPort;
    
    public UpdateUserUseCaseImpl (IUpdateUserPort updateUserPort, IGetUserByIdPort byIdPort)
    {
        _updateUserPort = updateUserPort;
        _getUserByIdPort = byIdPort;
    }

    public async Task<User> UpdateUser(UpdateUserCommand command)
    {
        var existingUser = await _getUserByIdPort.GetUserById(command.Id);
        if (existingUser is null)
        {
            throw new UserNotFoundException($"No se encontró el usuario con ID {command.Id}.");
        }
        existingUser.ApplyUpdate(command.Name, command.Email, command.IsActive);

        return await _updateUserPort.UpdateUser(existingUser);
    }
}