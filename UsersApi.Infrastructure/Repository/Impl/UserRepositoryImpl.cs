using Microsoft.EntityFrameworkCore;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Persistence;

namespace UsersApi.Infrastructure.Repository.Impl;

public class UserRepositoryImpl : IUserRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public UserRepositoryImpl(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }
    
    public async Task<int> SaveAsync(User user)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        await context.Users.AddAsync(user);

        await context.SaveChangesAsync();

        return user.Id;
    }
}