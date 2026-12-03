using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Domain.UseCases;

namespace UsersApi.Application.UseCasesImpl;

public class CreateCreateUserUseCaseImpl : ICreateUserUseCase
{
    private readonly IUserPersistencePort _userPersistencePort;
    private readonly IPasswordHasherPort _passwordHasher;

    public CreateCreateUserUseCaseImpl(IUserPersistencePort userPersistencePort, IPasswordHasherPort passwordHasher)
    {
        _userPersistencePort = userPersistencePort;
        _passwordHasher = passwordHasher;
    }

    public async Task<int> CreateUserAsync(User user, string password)
    {
        user.PasswordHash = _passwordHasher.HashPassword(password);
        return await _userPersistencePort.SaveAsync(user);
    }
    
}