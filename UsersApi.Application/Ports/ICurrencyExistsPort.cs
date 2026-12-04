namespace UsersApi.Application.Ports;

public interface ICurrencyExistsPort
{
    Task<bool> CurrencyExists(string code);
}