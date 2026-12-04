using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Currencies;

public interface IGetCurrenciesUseCase
{
    Task<List<Currency>> GetAllCurrencies();
}