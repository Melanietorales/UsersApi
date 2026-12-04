namespace UsersApi.Application.Currencies.Commands;

public class CreateCurrencyCommand
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public decimal RateToBase { get; set; }
}