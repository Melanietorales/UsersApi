using FluentValidation;
using UsersApi.Application.Ports;
using UsersApi.Application.Services;
using UsersApi.Application.Users.Commands;
using UsersApi.Domain.Entities;
using UsersApi.Domain.UseCases;

namespace UsersApi.Application.UseCasesImpl;

public class CreateCreateUserUseCaseImpl : ICreateUserUseCase
{
    private readonly UserCreator _userCreator;
    private readonly IValidator<CreateUserCommand> _validator;

    public CreateCreateUserUseCaseImpl(UserCreator userCreator,  IValidator<CreateUserCommand> validator)
    {
        _userCreator = userCreator;
        _validator = validator;
    }

    public async Task<int> CreateUserAsync(CreateUserCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);
        return await _userCreator.CreateAsync(command);
    }
    
}