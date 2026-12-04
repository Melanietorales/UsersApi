namespace UsersApi.Api.DTOs.Requests.Currencies;

public class ConvertCurrencyRequestDto
{
    public required string FromCurrencyCode { get; set; }
    public required string ToCurrencyCode { get; set; }
    public decimal Amount { get; set; }
}