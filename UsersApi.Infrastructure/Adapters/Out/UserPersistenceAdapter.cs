using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class UserPersistenceAdapter : IUserPersistencePort
{
    private readonly IUserRepository _userRepository;
    
    public UserPersistenceAdapter(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<int> SaveAsync(User user)
    {
        return _userRepository.SaveAsync(user);
    }
    
}