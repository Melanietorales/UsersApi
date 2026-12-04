using UsersApi.Application.Currencies.Commands;

namespace UsersApi.Application.UseCases.Currencies;

public interface ICreateCurrencyUseCase
{
    Task CreateCurrency(CreateCurrencyCommand command);
}