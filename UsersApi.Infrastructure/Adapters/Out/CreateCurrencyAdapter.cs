using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Repository;

namespace UsersApi.Infrastructure.Adapters.Out;

public class CreateCurrencyAdapter : ICreateCurrencyPort
{
    private readonly ICurrencyRepository _currencyRepository;

    public CreateCurrencyAdapter(ICurrencyRepository currencyRepository)
    {
        _currencyRepository = currencyRepository;
    }

    public async Task CreateCurrency(Currency currency)
    {
        await _currencyRepository.CreateCurrency(currency);
    }
}