using FluentValidation;
using UsersApi.Application.Currencies.Commands;
using UsersApi.Application.Exceptions;
using UsersApi.Application.Ports;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Currencies.Impl;

public class CreateCurrencyUseCaseImpl : ICreateCurrencyUseCase
{
    private readonly ICreateCurrencyPort _createCurrencyPort;
    private readonly ICurrencyExistsPort _currencyExistsPort;
    private readonly IValidator<CreateCurrencyCommand> _validator;

    public CreateCurrencyUseCaseImpl(
        ICreateCurrencyPort createCurrencyPort,
        ICurrencyExistsPort currencyExistsPort,
        IValidator<CreateCurrencyCommand> validator)
    {
        _createCurrencyPort = createCurrencyPort;
        _currencyExistsPort = currencyExistsPort;
        _validator = validator;
    }

    public async Task CreateCurrency(CreateCurrencyCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var code = command.Code.Trim().ToUpperInvariant();
        
        var isCurrencyExists = await _currencyExistsPort.CurrencyExists(code);

        if (isCurrencyExists)
        {
            throw new CurrencyAlreadyExistsException(
                $"Ya existe una moneda con el código {code}.");
        }

        var currency = new Currency
        {
            Code = code,
            Name = command.Name.Trim(),
            RateToBase = command.RateToBase
        };

        await _createCurrencyPort.CreateCurrency(currency);
    }
}