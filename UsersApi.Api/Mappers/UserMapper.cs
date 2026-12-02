using UsersApi.Api.DTOs.Requests.Users;
using UsersApi.Application.Users.Commands;
using UsersApi.Domain.Entities;

namespace UsersApi.Api.Mappers;

public class UserMapper
{
    public CreateUserCommand ToCommand(CreateUserRequestDto request)
    {
        return new CreateUserCommand
        {
            Name = request.Name,
            Email = request.Email,
            Password = request.Password
        };
    }
    public User ToEntity(CreateUserCommand request)
    {
        return new User
        {
            Name = request.Name,
            Email = request.Email
        };
    }
}