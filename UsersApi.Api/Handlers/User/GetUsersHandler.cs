using UsersApi.Api.DTOs.Response;
using UsersApi.Api.Mappers;
using UsersApi.Application.UseCases.Users;
using UsersApi.Application.Users.Queries;

namespace UsersApi.Api.Handlers.User;

public class GetUsersHandler
{
    private readonly IListUserUseCase _useCase;
    private readonly UserMapper _mapper;

    public GetUsersHandler(IListUserUseCase useCase, UserMapper mapper)
    {
        _useCase = useCase;
        _mapper = mapper;
    }

    public async Task<List<UsersResponseDto>> HandleAsync(bool? isActive)
    {
        var query = new GetUsersQuery(isActive);
        var users = await _useCase.GetUsers(query);
        return _mapper.ToResponseListDto(users);
    }
    
}
