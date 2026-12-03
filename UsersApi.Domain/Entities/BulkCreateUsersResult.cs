namespace UsersApi.Domain.Entities;

public class BulkCreateUsersResult
{
    public int Total { get; set; }
    public int Successful { get; set; }
    public int Failed { get; set; }
    public List<BulkCreateUserFailure> Failures { get; set; } = new();
}