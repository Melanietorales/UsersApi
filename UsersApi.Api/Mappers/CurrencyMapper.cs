using UsersApi.Api.DTOs.Requests.Currencies;
using UsersApi.Api.DTOs.Response;
using UsersApi.Application.Currencies.Commands;
using UsersApi.Domain.Entities;

namespace UsersApi.Api.Mappers;

public class CurrencyMapper
{
    public List<CurrencyDto> ToCurrencyDtos(List<Currency> currencies)
    {
        return currencies.Select(currency => new CurrencyDto
        {
            Id = currency.Id,
            Code = currency.Code,
            Name = currency.Name,
            RateToBase = currency.RateToBase
        }).ToList();
    }
    
    public CreateCurrencyCommand CreateCurrencyToCommand(
        CreateCurrencyRequestDto request)
    {
        return new CreateCurrencyCommand
        {
            Code = request.Code,
            Name = request.Name,
            RateToBase = request.RateToBase
        };
    }
}