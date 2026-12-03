namespace UsersApi.Application.Users.Queries;

public class GetUserByIdQuery
{
    public int Id  { get; }
    
    public GetUserByIdQuery(int id)
    {
        Id = id;
    }
    
}