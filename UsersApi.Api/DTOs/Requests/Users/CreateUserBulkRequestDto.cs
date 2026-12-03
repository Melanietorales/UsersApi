namespace UsersApi.Api.DTOs.Requests.Users;

public class CreateUserBulkRequestDto
{
    public List<CreateUserRequestDto> Users { get; set; } = new List<CreateUserRequestDto>();
}