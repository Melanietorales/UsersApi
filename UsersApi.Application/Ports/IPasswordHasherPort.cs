namespace UsersApi.Application.Ports;

public interface IPasswordHasherPort
{
    string HashPassword(string password);
}