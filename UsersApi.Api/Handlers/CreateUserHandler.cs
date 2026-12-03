using FluentValidation;
using UsersApi.Api.DTOs.Requests.Users;
using UsersApi.Api.Mappers;
using UsersApi.Application.Users.Commands;
using UsersApi.Domain.UseCases;

namespace UsersApi.Api.Handlers;

public class CreateUserHandler
{
    private readonly ICreateUserUseCase _createUserUseCase;
    private readonly UserMapper _userMapper;
    private readonly IValidator<CreateUserCommand> _validator;

    public CreateUserHandler(
        ICreateUserUseCase createUserUseCase,
        UserMapper userMapper,
        IValidator<CreateUserCommand> validator)
    {
        _createUserUseCase = createUserUseCase;
        _userMapper = userMapper;
        _validator = validator;
    }

    public async Task<int> HandleAsync(CreateUserRequestDto request)
    {
        var command = _userMapper.ToCommand(request);
        
        await _validator.ValidateAndThrowAsync(command);

        var user = _userMapper.ToEntity(command);

        return await _createUserUseCase.CreateUserAsync(user, command.Password);
    }
    
}