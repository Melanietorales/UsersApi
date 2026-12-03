using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;
using UsersApi.Domain.UseCases;

namespace UsersApi.Application.UseCases.Impl;

public class DeleteUserUseCaseImpl : IDeleteUserUseCase
{
    private readonly IDeleteUserPort _deleteuserPort;
    private readonly IGetUserByIdPort _getUserByIdPort;

    public DeleteUserUseCaseImpl(IDeleteUserPort deleteuserPort, IGetUserByIdPort getUserByIdPort)
    {
        _deleteuserPort = deleteuserPort;
        _getUserByIdPort = getUserByIdPort;
    }

    public async Task DeleteUserById(int id)
    {
        var existingUser = await _getUserByIdPort.GetUserById(id);
        if (existingUser is null)
        {
            throw new UserNotFoundException($"No se encontró el usuario con ID {id}.");
        }

        await _deleteuserPort.DeleteUserById(id);
    }
}