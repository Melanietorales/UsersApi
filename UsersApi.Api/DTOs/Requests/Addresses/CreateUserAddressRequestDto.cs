namespace UsersApi.Api.DTOs.Requests.Addresses;

public class CreateUserAddressRequestDto
{
    public required string Street { get; set; }
    public required string City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public required string Country { get; set; }
    
}