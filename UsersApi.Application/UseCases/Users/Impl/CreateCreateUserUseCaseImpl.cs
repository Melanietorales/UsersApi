using FluentValidation;
using UsersApi.Application.Services;
using UsersApi.Application.Users.Commands;

namespace UsersApi.Application.UseCases.Users.Impl;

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