using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;
using UsersApi.Application.Users.Queries;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Users.Impl;

public class GetUserByIdUseCaseImpl : IGetUserByIdUseCase
{
    private readonly IGetUserByIdPort _port;

    public GetUserByIdUseCaseImpl(IGetUserByIdPort port)
    {
        _port = port;
    }

    public async Task<User> GetUserById(GetUserByIdQuery query)
    {
        var user = await _port.GetUserById(query.Id);
        if (user == null)
        {
            throw new UserNotFoundException("El usuario no existe");
        }
        return user;
    }
}