using UsersApi.Domain.Entities;

namespace UsersApi.Infrastructure.Repository;

public interface ICurrencyRepository
{
    Task<List<Currency>> GetAllCurrencies();
    Task<bool> CurrencyExists(string code);
    Task CreateCurrency(Currency currency);
    Task<Currency?> GetCurrencyByCode(string code);
}