namespace  UsersApi.Application.UseCases.Users;

public interface IDeleteUserUseCase
{
    Task DeleteUserById(int id);
}