using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Persistence;

namespace UsersApi.Infrastructure.Repository.Impl;

public class UserRepositoryImpl : IUserRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly ILogger<UserRepositoryImpl> _logger;

    public UserRepositoryImpl(IDbContextFactory<AppDbContext> dbContextFactory, ILogger<UserRepositoryImpl> logger)
    {
        _dbContextFactory = dbContextFactory;
        _logger = logger;
        
    }
    
    public async Task<int> SaveAsync(User user)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        await context.Users.AddAsync(user);

        await context.SaveChangesAsync();

        return user.Id;
    }

    public async Task<List<User>> GetUsers(bool? isActive)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        var query = context.Users.AsNoTracking();

        if (isActive.HasValue)
        {
            query = query.Where(user => user.IsActive == isActive.Value);
        }
        return await query.ToListAsync();
    }

    public async Task<User?> GetUserById(int id)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User> UpdateUser(User user)
    {
        _logger.LogDebug($"Updating user with id {user.Id}");
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        context.Users.Update(user);
        await context.SaveChangesAsync();
        return user;
    }
    
    public async Task DeleteUserById(int id)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        context.Users.Remove(new User { Id = id });
        await context.SaveChangesAsync();
    }
}