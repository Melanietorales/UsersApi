using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Currencies.Impl;

public class GetCurrenciesUseCaseImpl : IGetCurrenciesUseCase
{
    private readonly IGetCurrenciesPort _getCurrenciesPort;

    public GetCurrenciesUseCaseImpl(IGetCurrenciesPort getCurrenciesPort)
    {
        _getCurrenciesPort = getCurrenciesPort;
    }

    public async Task<List<Currency>> GetAllCurrencies()
    {
        return await _getCurrenciesPort.GetAllCurrencies();
    }
}