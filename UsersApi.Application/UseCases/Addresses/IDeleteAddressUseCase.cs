namespace UsersApi.Application.UseCases.Addresses;

public interface IDeleteAddressUseCase
{
    Task DeleteAddress(int id);
}