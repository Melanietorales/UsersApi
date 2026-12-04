namespace UsersApi.Api.DTOs.Requests.Addresses;

public class UpdateAddressRequestDto
{
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? ZipCode { get; set; }
}