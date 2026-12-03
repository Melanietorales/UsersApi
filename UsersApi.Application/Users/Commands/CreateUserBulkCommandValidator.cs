using FluentValidation;

namespace UsersApi.Application.Users.Commands;

public class CreateUserBulkCommandValidator : AbstractValidator<CreateUserBulkCommand>
{
    public CreateUserBulkCommandValidator(IValidator<CreateUserCommand> userValidator)
    {
        RuleFor(x => x.Users)
            .NotEmpty()
            .WithMessage("Se debe enviar al menos un usuario.")
            .Must(users => users.Count <= 50)
            .WithMessage("No se pueden crear más de 50 usuarios por lote.");

        RuleForEach(x => x.Users)
            .SetValidator(userValidator);
    }
}