using FluentValidation;
using UsersApi.Application.Addresses.Commands;

namespace UsersApi.Application.Addresses.Queries;

public class CreateUserAddressCommandValidation : AbstractValidator<CreateUserAddressCommand>
{
    public CreateUserAddressCommandValidation()
    {
        RuleFor(x => x.Street)
            .NotEmpty()
            .WithMessage("El campo street no puede estar vacio.");

        RuleFor(x => x.City)
            .NotEmpty()
            .WithMessage("El campo ciudad no puede estar vacio.");
        
        RuleFor(x => x.Country)
            .NotEmpty()
            .WithMessage("El campo pais no puede estar vacio.");
    }
}