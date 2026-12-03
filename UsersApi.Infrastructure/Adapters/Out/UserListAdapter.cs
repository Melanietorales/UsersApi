using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class UserListAdapter : IUserListPort
{
    private readonly IUserRepository _userRepository;
    
    public UserListAdapter(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<List<User>> GetUsers(bool? isActive)
    {
        return _userRepository.GetUsers(isActive);
    }
    
}