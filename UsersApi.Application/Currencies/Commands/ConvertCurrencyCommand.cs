namespace UsersApi.Application.Currencies.Commands;

public class ConvertCurrencyCommand
{
    public required string FromCurrencyCode { get; set; }
    public required string ToCurrencyCode { get; set; }
    public decimal Amount { get; set; }
}