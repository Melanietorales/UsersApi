using FluentValidation;
using UsersApi.Api.DTOs.Requests.Users;
using UsersApi.Api.DTOs.Response;
using UsersApi.Api.Mappers;
using UsersApi.Application.Users.Commands;

namespace UsersApi.Api.Handlers;

public class CreateUserBulkHandler
{
    
    private readonly ICreateUserBulkUseCase _useCase;
    private readonly UserMapper _mapper;
    private readonly IValidator<CreateUserBulkCommand> _validator;

    public CreateUserBulkHandler(
        ICreateUserBulkUseCase useCase,
        UserMapper mapper,
        IValidator<CreateUserBulkCommand> validator)
    {
        _useCase = useCase;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<IReadOnlyList<UsersResponseDto>> CreateUserBulk(
        CreateUserBulkRequestDto request)
    {
        var command = _mapper.ToBulkCommand(request);
        await _validator.ValidateAndThrowAsync(command);

        var createdUsers = await _useCase.CreateUsers(command.Users);

        return createdUsers
            .Select(_mapper.ToResponse)
            .ToList();
    }
}