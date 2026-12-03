using UsersApi.Application.Ports;
using UsersApi.Application.Users.Queries;
using UsersApi.Domain.Entities;
using UsersApi.Domain.UseCases;

namespace UsersApi.Application.UseCasesImpl;

public class ListUserUseCaseImpl : IListUserUseCase
{
    
    private readonly IUserListPort _port;

    public ListUserUseCaseImpl(IUserListPort port)
    {
        _port = port;
    }

    public async Task<List<User>> GetUsers(GetUsersQuery query)
    {
        {
            return await _port.GetUsers(query.IsActive);
        }
    }
    
}