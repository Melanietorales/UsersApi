namespace UsersApi.Api.DTOs.Requests.Users;

public class UpdateUserRequestDto
{
    public required string Name { get; init; } 

    public required string Email { get; init; } 

    public required bool IsActive { get; init; }
}