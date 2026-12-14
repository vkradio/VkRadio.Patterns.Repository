using Microsoft.EntityFrameworkCore;

namespace VkRadio.Patterns.Repository.EfCore;

public sealed class DbContextFactoryAdapter<TContext>(IDbContextFactory<TContext> inner) : IDbContextFactory<DbContext>
    where TContext : DbContext
{
    public DbContext CreateDbContext() => inner.CreateDbContext();

    public async Task<DbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) => await inner.CreateDbContextAsync(cancellationToken);
}
