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

    public CreateUserHandler(
        ICreateUserUseCase createUserUseCase,
        UserMapper userMapper)
    {
        _createUserUseCase = createUserUseCase;
        _userMapper = userMapper;
    }

    public async Task<int> HandleAsync(CreateUserRequestDto request)
    {
        var command = _userMapper.ToCommand(request);
        
        return await _createUserUseCase.CreateUserAsync(command);
    }
    
}