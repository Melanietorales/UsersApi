namespace UsersApi.Application.UseCases;

public interface IDeleteAddressUseCase
{
    Task DeleteAddress(int id);
}