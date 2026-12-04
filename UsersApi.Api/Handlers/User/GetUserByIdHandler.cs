using FluentValidation;
using UsersApi.Api.DTOs.Response;
using UsersApi.Api.Mappers;
using UsersApi.Application.UseCases.Users;
using UsersApi.Application.Users.Queries;

namespace UsersApi.Api.Handlers.User;

public class GetUserByIdHandler
{
    private readonly IGetUserByIdUseCase _useCase;
    private readonly UserMapper _mapper;
    
    
    public GetUserByIdHandler(IGetUserByIdUseCase useCase, UserMapper mapper) 
    {
        _useCase = useCase;
        _mapper = mapper;
    }

    public async Task<UsersResponseDto> HandleAsync(int id)
    {
        var query = new GetUserByIdQuery(id);
        var user = await _useCase.GetUserById(query);
        return _mapper.ToResponseDto(user);
    }
}