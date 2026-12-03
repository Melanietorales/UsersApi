using UsersApi.Application.Ports;
using UsersApi.Application.Users.Commands;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.Services;

public class UserCreator
{
    private readonly IUserPersistencePort _userPersistencePort;
    private readonly IPasswordHasherPort _passwordHasherPort;

    public UserCreator(
        IUserPersistencePort userPersistencePort,
        IPasswordHasherPort passwordHasherPort)
    {
        _userPersistencePort = userPersistencePort;
        _passwordHasherPort = passwordHasherPort;
    }

    public async Task<int> CreateAsync(CreateUserCommand command)
    {
        var user = new User
        {
            Name = command.Name,
            Email = command.Email,
            PasswordHash = _passwordHasherPort.HashPassword(command.Password)
        };

        return await _userPersistencePort.SaveAsync(user);
    }
}