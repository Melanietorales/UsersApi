using UsersApi.Application.Users.Queries;
using UsersApi.Domain.Entities;

namespace UsersApi.Domain.UseCases;

public interface IListUserUseCase
{
    Task<List<User>> GetUsers(GetUsersQuery query);
}
