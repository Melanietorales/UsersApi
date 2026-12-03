using UsersApi.Application.Users.Commands;
using UsersApi.Domain.Entities;

namespace UsersApi.Domain.UseCases;

public interface IUpdateUserUseCase
{
    Task<User> UpdateUser (UpdateUserCommand command);
}