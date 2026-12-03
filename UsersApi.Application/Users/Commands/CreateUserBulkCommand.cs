namespace UsersApi.Application.Users.Commands;

public class CreateUserBulkCommand
{
    public List<CreateUserCommand> Users { get; set; } = new();
}