namespace UsersApi.Api.DTOs.Response;

public class CreateUserBulkResponseDto
{
    public int TotalReceived { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public List<UsersResponseDto> CreatedUsers { get; set; } = new List<UsersResponseDto>();
    public List<BulkUserErrorDto> Errors { get; set; } = new List<BulkUserErrorDto>();
}