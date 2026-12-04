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
    private IValidator<GetUserByIdQuery> _validator;
    
    public GetUserByIdHandler(IGetUserByIdUseCase useCase, UserMapper mapper, IValidator<GetUserByIdQuery> validator) 
    {
        _useCase = useCase;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<UsersResponseDto> HandleAsync(int id)
    {
        var query = new GetUserByIdQuery(id);
        await _validator.ValidateAndThrowAsync(query);
        var user = await _useCase.GetUserById(query);
        return _mapper.ToResponseDto(user);
    }
}