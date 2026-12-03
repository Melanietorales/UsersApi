using UsersApi.Application.Users.Queries;
using UsersApi.Domain.Entities;

namespace UsersApi.Domain.UseCases;

public interface IGetUserByIdUseCase
{
    Task<User> GetUserById(GetUserByIdQuery query);
}