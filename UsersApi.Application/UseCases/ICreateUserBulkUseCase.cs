using UsersApi.Application.Users.Commands;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases;

public interface ICreateUserBulkUseCase
{
    Task<BulkCreateUsersResult> CreateUsersBulk(CreateUserBulkCommand command);
}