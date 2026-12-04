namespace UsersApi.Api.DTOs.Response;

public class CurrencyDto
{
    public int Id { get; set; }

    public required string Code { get; set; } 

    public required string Name { get; set; }

    public decimal RateToBase { get; set; }
}