using UsersApi.Api.DTOs.Requests.Currencies;
using UsersApi.Api.Mappers;
using UsersApi.Application.UseCases.Currencies;

namespace UsersApi.Api.Handlers.Currencies;

public class CreateCurrencyHandler
{
    private readonly ICreateCurrencyUseCase _useCase;
    private readonly CurrencyMapper _mapper;

    public CreateCurrencyHandler(
        ICreateCurrencyUseCase useCase,
        CurrencyMapper mapper)
    {
        _useCase = useCase;
        _mapper = mapper;
    }

    public async Task HandleAsync(CreateCurrencyRequestDto request)
    {
        var command = _mapper.CreateCurrencyToCommand(request);

        await _useCase.CreateCurrency(command);
    }
}