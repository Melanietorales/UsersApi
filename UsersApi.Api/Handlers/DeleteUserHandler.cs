using FluentValidation;
using UsersApi.Api.Mappers;
using UsersApi.Application.Users.Queries;
using UsersApi.Domain.UseCases;

namespace UsersApi.Api.Handlers;

public class DeleteUserHandler
{
    private readonly IDeleteUserUseCase _useCase;
    private IValidator<GetUserByIdQuery> _validator;

    public DeleteUserHandler (IDeleteUserUseCase useCase, IValidator<GetUserByIdQuery> validator)
    {
        _useCase = useCase;
        _validator = validator;
    }

    public async Task HandleAsync(int id)
    {
        var query = new GetUserByIdQuery(id);
        await _validator.ValidateAndThrowAsync(query);
        await _useCase.DeleteUserById(id);
    }
}