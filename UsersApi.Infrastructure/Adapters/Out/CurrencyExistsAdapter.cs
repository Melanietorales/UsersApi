using UsersApi.Application.Ports;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class CurrencyExistsAdapter : ICurrencyExistsPort
{
    private readonly ICurrencyRepository _currencyRepository;

    public CurrencyExistsAdapter(ICurrencyRepository currencyRepository)
    {
        _currencyRepository = currencyRepository;
    }

    public async Task<bool> CurrencyExists(string code)
    {
        return await _currencyRepository.CurrencyExists(code);
    }
}