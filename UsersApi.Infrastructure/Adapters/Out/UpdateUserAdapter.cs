using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class UpdateUserAdapter : IUpdateUserPort
{
    private readonly IUserRepository _userRepository;
    
    public UpdateUserAdapter(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User> UpdateUser(User user)
    {
        return await _userRepository.UpdateUser(user);
    }
}