namespace UsersApi.Api.DTOs.Response;

public class CurrencyDto
{
    public int Id { get; set; }

    public string Code { get; set; } 

    public string Name { get; set; }

    public decimal RateToBase { get; set; }
}