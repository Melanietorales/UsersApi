namespace UsersApi.Domain.Entities;

public class BulkCreateUserFailure
{
    public string Email { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}