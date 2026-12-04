using UsersApi.Application.UseCases.Addresses;

namespace UsersApi.Api.Handlers.Address;

public class DeleteAddressHandler
{
    private readonly IDeleteAddressUseCase _useCase;

    public DeleteAddressHandler(IDeleteAddressUseCase useCase)
    {
        _useCase = useCase;
    }

    public async Task HandleAsync(int id)
    {
        await _useCase.DeleteAddress(id);
    }
}