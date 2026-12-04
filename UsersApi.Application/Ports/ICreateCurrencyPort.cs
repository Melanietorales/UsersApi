using UsersApi.Domain.Entities;

namespace UsersApi.Application.Ports;

public interface ICreateCurrencyPort
{
    Task CreateCurrency(Currency currency);
    
}