using UsersApi.Application.Currencies.Commands;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Currencies;

public interface IConvertCurrencyUseCase
{
    Task<CurrencyConversionResult> ConvertCurrency(
        ConvertCurrencyCommand command);
}