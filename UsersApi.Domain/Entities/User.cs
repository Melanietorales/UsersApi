namespace UsersApi.Domain.Entities;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    
    public void ApplyUpdate(string? name, string? email, bool? isActive)
    {
        if (name is not null)
        {
            Name = name.Trim();
        }

        if (email is not null)
        {
            Email = email.Trim();
        }

        if (isActive.HasValue)
        {
            IsActive = isActive.Value;
        }
    }
}