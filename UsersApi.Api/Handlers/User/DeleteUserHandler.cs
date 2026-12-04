using FluentValidation;
using UsersApi.Application.UseCases.Users;
using UsersApi.Application.Users.Queries;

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