using FluentValidation;
using UsersApi.Application.Currencies.Commands;
using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Currencies.Impl;

public class ConvertCurrencyUseCaseImpl : IConvertCurrencyUseCase
{
    private readonly ICurrencyExistsPort _getCurrenciesPort;
    private readonly IValidator<ConvertCurrencyCommand> _validator;

    public ConvertCurrencyUseCaseImpl(
        ICurrencyExistsPort getCurrencyByCodePort,
        IValidator<ConvertCurrencyCommand> validator)
    {
        _getCurrenciesPort = getCurrencyByCodePort;
        _validator = validator;
    }

    public async Task<CurrencyConversionResult> ConvertCurrency(
        ConvertCurrencyCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var (fromCurrency, toCurrency) =
            await GetCurrenciesAsync(command);

        var convertedAmount = CalculateConversion(
            command.Amount,
            fromCurrency,
            toCurrency);

        return CreateResult(command, fromCurrency, toCurrency, convertedAmount);
    }
    
    private async Task<(Currency From, Currency To)> GetCurrenciesAsync(
        ConvertCurrencyCommand command)
    {
        var fromCode = command.FromCurrencyCode.Trim().ToUpperInvariant();
        var toCode = command.ToCurrencyCode.Trim().ToUpperInvariant();

        var fromTask = _getCurrenciesPort.GetCurrencyByCode(fromCode);
        var toTask = _getCurrenciesPort.GetCurrencyByCode(toCode);

        await Task.WhenAll(fromTask, toTask);

        var fromCurrency = await fromTask;
        var toCurrency = await toTask;

        if (fromCurrency is null || toCurrency is null)
        {
            throw new CurrencyNotFoundException(
                "Una o ambas monedas no existen.");
        }

        return (fromCurrency, toCurrency);
    }
    
    private decimal CalculateConversion(
        decimal amount,
        Currency fromCurrency,
        Currency toCurrency)
    {
        var amountBase = amount * fromCurrency.RateToBase;

        return amountBase / toCurrency.RateToBase;
    }
    
    private CurrencyConversionResult CreateResult(
        ConvertCurrencyCommand command,
        Currency fromCurrency,
        Currency toCurrency,
        decimal convertedAmount)
    {
        return new CurrencyConversionResult
        {
            FromCurrency = fromCurrency.Code,
            ToCurrency = toCurrency.Code,
            OriginalAmount = command.Amount,
            ConvertedAmount = convertedAmount
        };
    }
}