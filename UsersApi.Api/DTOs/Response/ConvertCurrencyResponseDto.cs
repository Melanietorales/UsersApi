namespace UsersApi.Api.DTOs.Response;

public class ConvertCurrencyResponseDto
{
    public required string FromCurrency { get; set; } 
    public required string ToCurrency { get; set; }
    public decimal OriginalAmount { get; set; }
    public decimal ConvertedAmount { get; set; }
}