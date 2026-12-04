using UsersApi.Api.DTOs.Requests.Users;
using UsersApi.Api.Mappers;
using UsersApi.Application.UseCases.Users;

namespace UsersApi.Api.Handlers.User;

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