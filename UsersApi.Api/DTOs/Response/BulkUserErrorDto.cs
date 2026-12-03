namespace UsersApi.Api.DTOs.Response;

public class BulkUserErrorDto
{
    public int Index { get; set; }
    public string? Email { get; set; }
    public string Reason { get; set; } = string.Empty;

    public BulkUserErrorDto(int index, string? email, string reason)
    {
        Index = index;
        Email = email;
        Reason = reason;
    }
}