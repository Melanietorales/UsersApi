namespace UsersApi.Api.DTOs.Requests.Users;

public class UpdateUserRequestDto
{
    public string? Name { get; init; } 

    public string? Email { get; init; } 

    public bool? IsActive { get; init; }
}