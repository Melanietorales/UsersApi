using UsersApi.Application.Users.Commands;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Users;

public interface IUpdateUserUseCase
{
    Task<User> UpdateUser (UpdateUserCommand command);
}