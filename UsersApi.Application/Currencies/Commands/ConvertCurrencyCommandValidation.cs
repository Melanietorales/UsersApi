using FluentValidation;

namespace UsersApi.Application.Currencies.Commands;

public class ConvertCurrencyCommandValidation : AbstractValidator<ConvertCurrencyCommand>
{
    public ConvertCurrencyCommandValidation()
    {
        RuleFor(c => c.Amount)
            .GreaterThan(0)
            .WithMessage("El monto debe ser mayor que cero.");

        RuleFor(c => c.FromCurrencyCode)
            .NotEmpty()
            .WithMessage("La moneda de origen es obligatoria.");

        RuleFor(c => c.ToCurrencyCode)
            .NotEmpty()
            .WithMessage("La moneda de destino es obligatoria.");
    }
}