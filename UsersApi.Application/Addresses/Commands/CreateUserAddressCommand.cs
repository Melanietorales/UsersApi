namespace UsersApi.Application.Addresses.Commands;

public class CreateUserAddressCommand
{
    public int UserId { get; set; }
    public required string Street { get; set; }
    public required string City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public required string Country { get; set; }
}