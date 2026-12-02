using FluentValidation;
using UsersApi.Api.DTOs.Requests.Users;
using UsersApi.Api.Mappers;
using UsersApi.Application.Users.Commands;
using UsersApi.Domain.UseCases;

namespace UsersApi.Api.Handlers;

public class CreateUserHandler
{
    private readonly IUserUseCase _userUseCase;
    private readonly UserMapper _userMapper;
    private readonly IValidator<CreateUserCommand> _validator;

    public CreateUserHandler(
        IUserUseCase userUseCase,
        UserMapper userMapper,
        IValidator<CreateUserCommand> validator)
    {
        _userUseCase = userUseCase;
        _userMapper = userMapper;
        _validator = validator;
    }

    public async Task<int> HandleAsync(CreateUserRequestDto request)
    {
        var command = _userMapper.ToCommand(request);
        
        await _validator.ValidateAndThrowAsync(command);

        var user = _userMapper.ToEntity(command);

        return await _userUseCase.CreateUserAsync(user, command.Password);
    }
    
}