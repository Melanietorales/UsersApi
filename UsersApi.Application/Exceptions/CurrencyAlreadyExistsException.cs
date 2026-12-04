namespace UsersApi.Application.Exceptions;

public class CurrencyAlreadyExistsException : Exception
{
    public CurrencyAlreadyExistsException(string message) : base(message)
    {
    }
}