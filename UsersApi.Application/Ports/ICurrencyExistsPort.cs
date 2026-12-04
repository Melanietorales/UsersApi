using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface ICurrencyExistsPort
{
    Task<bool> CurrencyExists(string code);
    Task<Currency?> GetCurrencyByCode(string code);
}