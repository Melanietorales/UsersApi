using FluentValidation;

namespace UsersApi.Application.Currencies.Commands;

public class CreateCurrencyCommandValidation : AbstractValidator<CreateCurrencyCommand>
{
    public CreateCurrencyCommandValidation()
    {
        RuleFor(c => c.Code)
            .NotEmpty()
            .WithMessage("El código de moneda es obligatorio.");

        RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("El nombre de la moneda es obligatorio.");

        RuleFor(c => c.RateToBase)
            .GreaterThan(0)
            .WithMessage("La tasa respecto a la moneda base debe ser mayor que cero.");
    }
}