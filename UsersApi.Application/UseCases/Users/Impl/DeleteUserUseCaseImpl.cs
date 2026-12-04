using FluentValidation;
using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;
using UsersApi.Application.Users.Queries;

namespace UsersApi.Application.UseCases.Users.Impl;

public class DeleteUserUseCaseImpl : IDeleteUserUseCase
{
    private readonly IDeleteUserPort _deleteuserPort;
    private readonly IGetUserByIdPort _getUserByIdPort;
    private IValidator<GetUserByIdQuery> _validator;

    public DeleteUserUseCaseImpl(
        IDeleteUserPort deleteuserPort, 
        IGetUserByIdPort getUserByIdPort, 
        IValidator<GetUserByIdQuery> validator)
    {
        _deleteuserPort = deleteuserPort;
        _getUserByIdPort = getUserByIdPort;
        _validator = validator;
    }

    public async Task DeleteUserById(GetUserByIdQuery query)
    {
        await _validator.ValidateAndThrowAsync(query);
        var existingUser = await _getUserByIdPort.GetUserById(query.Id);
        if (existingUser is null)
        {
            throw new UserNotFoundException($"No se encontró el usuario con ID {query.Id}.");
        }

        await _deleteuserPort.DeleteUserById(query.Id);
    }
}