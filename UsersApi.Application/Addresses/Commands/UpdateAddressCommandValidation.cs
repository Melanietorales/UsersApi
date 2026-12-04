using FluentValidation;

namespace UsersApi.Application.Addresses.Commands;

public class UpdateAddressCommandValidation : AbstractValidator<UpdateAddressCommand>
{
    public UpdateAddressCommandValidation()
    {
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("El ID de la dirección debe ser mayor que cero.");

            RuleFor(x => x.Street)
                .NotEmpty()
                .WithMessage("La calle es obligatoria.");

            RuleFor(x => x.City)
                .NotEmpty()
                .WithMessage("La ciudad es obligatoria.");

            RuleFor(x => x.Country)
                .NotEmpty()
                .WithMessage("El país es obligatorio.");
        }
    }
}