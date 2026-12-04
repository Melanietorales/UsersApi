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
    private readonly IValidator<UpdateUserCommand> _validator;

    public UpdateUserHandler(IUpdateUserUseCase useCase, UserMapper mapper,  IValidator<UpdateUserCommand> validator)
    {
        _useCase = useCase;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<UsersResponseDto> HandleAsync(
        int id,
        UpdateUserRequestDto request)
    {
        
        var command = _mapper.ToUpdateUserCommand(id, request);

        await _validator.ValidateAndThrowAsync(command);

        var updatedUser = await _useCase.UpdateUser(command);

        return _mapper.ToResponseDto(updatedUser);
    }
}