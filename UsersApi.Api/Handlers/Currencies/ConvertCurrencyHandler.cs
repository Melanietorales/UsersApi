using UsersApi.Api.DTOs.Requests.Currencies;
using UsersApi.Api.DTOs.Response;
using UsersApi.Api.Mappers;
using UsersApi.Application.Currencies.Commands;
using UsersApi.Application.UseCases.Currencies;

namespace UsersApi.Api.Handlers.Currencies;

public class ConvertCurrencyHandler
{
    private readonly IConvertCurrencyUseCase _useCase;
    private readonly CurrencyMapper _mapper;

    public ConvertCurrencyHandler(
        IConvertCurrencyUseCase useCase,
        CurrencyMapper mapper)
    {
        _useCase = useCase;
        _mapper = mapper;
    }

    public async Task<ConvertCurrencyResponseDto> HandleAsync(
        ConvertCurrencyRequestDto request)
    {
        var command = _mapper.ConvertCurrencyToCommand(request);
        var result = await _useCase.ConvertCurrency(command);

        return _mapper.ToConvertCurrencyResponseDto(result);
    }
}