namespace UsersApi.Application.Users.Commands;

public class UpdateUserCommand
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public string? Email { get; init; }
    public bool? IsActive { get; init; }
}