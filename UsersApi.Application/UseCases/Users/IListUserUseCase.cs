using UsersApi.Application.Users.Queries;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Users;

public interface IListUserUseCase
{
    Task<List<User>> GetUsers(GetUsersQuery query);
}
