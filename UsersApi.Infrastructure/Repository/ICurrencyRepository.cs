using UsersApi.Domain.Entities;

namespace UsersApi.Infrastructure.Repository;

public interface ICurrencyRepository
{
    Task<List<Currency>> GetAllCurrencies();
}