using FluentValidation;
using UsersApi.Api.DTOs.Requests.Users;
using UsersApi.Api.DTOs.Response;
using UsersApi.Api.Mappers;
using UsersApi.Application.UseCases.Users;
using UsersApi.Application.Users.Commands;

namespace UsersApi.Api.Handlers.User;

public class UpdateUserHandler
{
    private readonly IUpdateUserUseCase _useCase;
    private readonly UserMapper _mapper;

    public UpdateUserHandler(IUpdateUserUseCase useCase, UserMapper mapper)
    {
        _useCase = useCase;
        _mapper = mapper;
    }

    public async Task<UsersResponseDto> HandleAsync(
        int id,
        UpdateUserRequestDto request)
    {
        
        var command = _mapper.ToUpdateUserCommand(id, request);
        
        var updatedUser = await _useCase.UpdateUser(command);

        return _mapper.ToResponseDto(updatedUser);
    }
}