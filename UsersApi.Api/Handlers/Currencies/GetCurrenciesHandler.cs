using UsersApi.Api.DTOs.Response;
using UsersApi.Api.Mappers;
using UsersApi.Application.UseCases.Currencies;

namespace UsersApi.Api.Handlers.Currencies;

public class GetCurrenciesHandler
{
    private readonly IGetCurrenciesUseCase _useCase;
    private readonly CurrencyMapper _mapper;

    public GetCurrenciesHandler(
        IGetCurrenciesUseCase useCase,
        CurrencyMapper mapper)
    {
        _useCase = useCase;
        _mapper = mapper;
    }

    public async Task<List<CurrencyDto>> HandleAsync()
    {
        var currencies = await _useCase.GetAllCurrencies();

        return _mapper.ToCurrencyDtos(currencies);
    }
}