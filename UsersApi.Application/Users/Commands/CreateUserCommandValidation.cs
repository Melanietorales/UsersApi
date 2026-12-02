using FluentValidation;

namespace UsersApi.Application.Users.Commands;


public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("El nombre no puede estar vacio.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("El email no puede estar vacio.")
            .EmailAddress()
            .WithMessage("El formato del email es inválido.");
    }
}