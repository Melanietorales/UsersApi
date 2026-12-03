namespace UsersApi.Domain.UseCases;

public interface IDeleteUserUseCase
{
    Task DeleteUserById(int id);
}