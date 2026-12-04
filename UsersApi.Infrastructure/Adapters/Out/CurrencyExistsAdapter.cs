using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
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
    
    public async Task<Currency?> GetCurrencyByCode(string code)
    {
        return await _currencyRepository.GetCurrencyByCode(code);
    }
}