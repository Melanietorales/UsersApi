namespace UsersApi.Application.Users.Queries;

public class GetUsersQuery
{
    public bool? IsActive { get; set; }

    public GetUsersQuery(bool? isActive)
    {
        IsActive = isActive;
    }
}