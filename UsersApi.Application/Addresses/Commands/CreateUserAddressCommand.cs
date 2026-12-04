namespace UsersApi.Application.Addresses.Commands;

public class CreateUserAddressCommand
{
    public int UserId { get; set; }
    public string Street { get; set; }
    public string City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string Country { get; set; }
}