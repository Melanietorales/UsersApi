using Microsoft.EntityFrameworkCore;
using UsersApi.Domain.Entities;

namespace UsersApi.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    public DbSet<User> Users { get; set; }

    public DbSet<Address> Addresses { get; set; }

   // public DbSet<Currency> Currencies { get; set; }
   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
       base.OnModelCreating(modelBuilder);

       modelBuilder.ApplyConfigurationsFromAssembly(
           typeof(AppDbContext).Assembly);
   }
}