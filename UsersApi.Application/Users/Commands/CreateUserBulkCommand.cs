namespace UsersApi.Application.Users.Commands;

public record CreateUserBulkCommand(IReadOnlyList<CreateUserCommand> Users);