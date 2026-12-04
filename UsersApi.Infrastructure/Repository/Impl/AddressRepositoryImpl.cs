using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Persistence;

namespace UsersApi.Infrastructure.Repository.Impl;

public class AddressRepositoryImpl : IAddressRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly ILogger<AddressRepositoryImpl> _logger;

    public AddressRepositoryImpl(IDbContextFactory<AppDbContext> dbContextFactory, ILogger<AddressRepositoryImpl> logger)
    {
        _dbContextFactory = dbContextFactory;
        _logger = logger;
        
    }
    
    public async Task<int> CreateUserAddress(Address address)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        await context.Addresses.AddAsync(address);
        await context.SaveChangesAsync();

        return address.Id;
    }

    public async Task<List<Address>> GetUserAddresses(int userId)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        return await context.Addresses
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .ToListAsync();
    }

    public async Task<Address?> GetAddressById(int addressId)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        return await context.Addresses
            .FirstOrDefaultAsync(a => a.Id == addressId);
    }

    public async Task UpdateAddress(Address address)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        context.Addresses.Update(address);
        await context.SaveChangesAsync();
    }
    
    public async Task DeleteAddress(Address address)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        context.Addresses.Remove(address);

        await context.SaveChangesAsync();
    }
}