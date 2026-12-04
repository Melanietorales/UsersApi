using Microsoft.EntityFrameworkCore;
using UsersApi.Domain.Entities;
using UsersApi.Infrastructure.Persistence;

namespace UsersApi.Infrastructure.Repository.Impl;

public class CurrencyRepositoryImpl : ICurrencyRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public CurrencyRepositoryImpl(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<List<Currency>> GetAllCurrencies()
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        return await context.Currencies
            .AsNoTracking()
            .ToListAsync();
    }
    
    public async Task<bool> CurrencyExists(string code)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        return await context.Currencies
            .AnyAsync(c => c.Code == code);
    }
    
    public async Task CreateCurrency(Currency currency)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        await context.Currencies.AddAsync(currency);
        await context.SaveChangesAsync();
    }
    public async Task<Currency?> GetCurrencyByCode(string code)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        return await context.Currencies
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Code == code);
    }
    
}