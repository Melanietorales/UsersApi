using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface IGetCurrenciesPort
{
    Task<List<Currency>> GetAllCurrencies();
}