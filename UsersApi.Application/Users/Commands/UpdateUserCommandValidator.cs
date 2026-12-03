using FluentValidation;

namespace UsersApi.Application.Users.Commands;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public  UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id) 
            .NotEmpty()
            .WithMessage("Se requiere el Id del usuario.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("El nombre no puede estar vacío.")
            .When(x => x.Name is not null);
        
        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("El formato del email es inválido.")
            .When(x => x.Email is not null);
    }
}