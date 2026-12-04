namespace UsersApi.Api.DTOs.Requests.Currencies;

public class CreateCurrencyRequestDto
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public decimal RateToBase { get; set; }
}