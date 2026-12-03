using UsersApi.Application.Ports;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class DeleteUserAdapter : IDeleteUserPort
{
    private readonly IUserRepository _userRepository;
    
    public DeleteUserAdapter(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task DeleteUserById(int id)
    {
        await _userRepository.DeleteUserById(id);
    }
}