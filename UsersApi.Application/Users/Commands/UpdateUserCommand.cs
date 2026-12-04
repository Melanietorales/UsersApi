namespace UsersApi.Application.Users.Commands;

public class UpdateUserCommand
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string Email { get; init; }
    public required bool IsActive { get; init; }
}