using Microsoft.AspNetCore.Identity;
using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;

namespace UsersApi.Infrastructure.Adapters.Out;

public class PasswordHasherAdapter : IPasswordHasherPort
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword(
            new User(),
            password
        );
    }
}