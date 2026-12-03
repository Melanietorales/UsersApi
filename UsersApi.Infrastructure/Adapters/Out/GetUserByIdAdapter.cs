using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class GetUserByIdAdapter : IGetUserByIdPort
{
    private readonly IUserRepository _repository;
    
    public GetUserByIdAdapter(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<User?> GetUserById(int id)
    {
        return await  _repository.GetUserById(id);
    }
}