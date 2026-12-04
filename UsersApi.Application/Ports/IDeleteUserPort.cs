namespace UsersApi.Application.Ports;

public interface IDeleteUserPort
{
    Task DeleteUserById(int id);
}