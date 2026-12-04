using FluentValidation;
using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;
using UsersApi.Application.Users.Queries;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Users.Impl;

public class GetUserByIdUseCaseImpl : IGetUserByIdUseCase
{
    private readonly IGetUserByIdPort _port;
    private IValidator<GetUserByIdQuery> _validator;

    public GetUserByIdUseCaseImpl(IGetUserByIdPort port,  IValidator<GetUserByIdQuery> validator)
    {
        _port = port;
        _validator = validator;
    }

    public async Task<User> GetUserById(GetUserByIdQuery query)
    {
        await _validator.ValidateAndThrowAsync(query);
        var user = await _port.GetUserById(query.Id);
        if (user == null)
        {
            throw new UserNotFoundException($"No se encontró el usuario con ID {query.Id}.");
        }
        return user;
    }
}