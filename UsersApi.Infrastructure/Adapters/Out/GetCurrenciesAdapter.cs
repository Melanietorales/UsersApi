using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class GetCurrenciesAdapter : IGetCurrenciesPort
{
    private readonly ICurrencyRepository _currencyRepository;

    public GetCurrenciesAdapter(ICurrencyRepository currencyRepository)
    {
        _currencyRepository = currencyRepository;
    }

    public async Task<List<Currency>> GetAllCurrencies()
    {
        return await _currencyRepository.GetAllCurrencies();
    }
}