using UsersApi.Api.DTOs.Requests.Users;
using UsersApi.Api.Mappers;
using UsersApi.Application.UseCases.Users;
using UsersApi.Domain.Entities;

namespace UsersApi.Api.Handlers.User;

public class CreateUserBulkHandler
{
    
    private readonly ICreateUserBulkUseCase _useCase;
    private readonly UserMapper _mapper;
    public CreateUserBulkHandler(
        ICreateUserBulkUseCase useCase,
        UserMapper mapper)
    {
        _useCase = useCase;
        _mapper = mapper;
    }

    public async Task<BulkCreateUsersResult> Handle(CreateUserBulkRequestDto request)
    {
        var command = _mapper.ToBulkCommand(request);
        
        return await _useCase.CreateUsersBulk(command);
    }
}