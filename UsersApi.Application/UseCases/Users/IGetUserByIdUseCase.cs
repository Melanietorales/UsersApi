using UsersApi.Application.Users.Queries;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Users;

public interface IGetUserByIdUseCase
{
    Task<User> GetUserById(GetUserByIdQuery query);
}