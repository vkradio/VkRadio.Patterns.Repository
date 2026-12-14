using Microsoft.EntityFrameworkCore;
using VkRadio.Patterns.Guards;
using VkRadio.Patterns.Specification;

namespace VkRadio.Patterns.Repository.EfCore;

public class EfCoreRepository<TEntity> : IAsyncRepository<TEntity>
    where TEntity : BaseEntity, IAggregateRoot
{
    protected readonly IDbContextFactory<DbContext> _dbContextFactory;

    protected virtual async Task UpdateCoreAsync(DbContext dbContext, TEntity entity, CancellationToken cancellationToken = default)
    {
        var oldEntity = await dbContext.Set<TEntity>().FindAsync(new object[] { entity.Id }, cancellationToken: cancellationToken).ConfigureAwait(false);

        if (oldEntity is null)
        {
            throw new InvalidOperationException($"{nameof(oldEntity)} is null");
        }

        dbContext.Entry(oldEntity).CurrentValues.SetValues(entity);

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public EfCoreRepository(IDbContextFactory<DbContext> dbContextFactory)
    {
        _dbContextFactory = GuardRule.Forbid.Null(dbContextFactory, nameof(dbContextFactory));
    }

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var keyValues = new object[] { id };

        return await dbContext.Set<TEntity>().FindAsync(keyValues, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<TEntity>> ListAllAsync(CancellationToken cancellationToken = default)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        return await dbContext.Set<TEntity>().ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<TEntity>> ListAsync(ISpecification<TEntity> spec, CancellationToken cancellationToken = default)
    {
        GuardRule.Forbid.Null(spec, nameof(spec));

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var specificationResult = ApplySpecification(dbContext, spec);

        return await specificationResult.ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<int> CountAsync(ISpecification<TEntity> spec, CancellationToken cancellationToken = default)
    {
        GuardRule.Forbid.Null(spec, nameof(spec));

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var specificationResult = ApplySpecification(dbContext, spec);

        return await specificationResult.CountAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        GuardRule.Forbid.Null(entity, nameof(entity));

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        await dbContext.Set<TEntity>().AddAsync(entity, cancellationToken).ConfigureAwait(false);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return entity;
    }

    public async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        GuardRule.Forbid.Null(entity, nameof(entity));

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        await UpdateCoreAsync(dbContext, entity, cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        GuardRule.Forbid.Null(entity, nameof(entity));

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        dbContext.Set<TEntity>().Remove(entity);

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<TEntity> FirstAsync(ISpecification<TEntity> spec, CancellationToken cancellationToken = default)
    {
        GuardRule.Forbid.Null(spec, nameof(spec));

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var specificationResult = ApplySpecification(dbContext, spec);

        return await specificationResult.FirstAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<TEntity?> FirstOrDefaultAsync(ISpecification<TEntity> spec, CancellationToken cancellationToken = default)
    {
        GuardRule.Forbid.Null(spec, nameof(spec));

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var specificationResult = ApplySpecification(dbContext, spec);

        return await specificationResult.FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<TEntity> SingleAsync(ISpecification<TEntity> spec, CancellationToken cancellationToken = default)
    {
        GuardRule.Forbid.Null(spec, nameof(spec));

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var specificationResult = ApplySpecification(dbContext, spec);

        return await specificationResult.SingleAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<TEntity?> SingleOrDefaultAsync(ISpecification<TEntity> spec, CancellationToken cancellationToken = default)
    {
        GuardRule.Forbid.Null(spec, nameof(spec));

        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var specificationResult = ApplySpecification(dbContext, spec);

        return await specificationResult.SingleOrDefaultAsync(cancellationToken).ConfigureAwait(false);
    }

    private IQueryable<TEntity> ApplySpecification(DbContext dbContext, ISpecification<TEntity> spec)
    {
        //var evaluator = new SpecificationEvaluator<TEntity>();
        //return evaluator.GetQuery(_dbContext.Set<TEntity>().AsQueryable(), spec);
        return SpecificationEvaluator.ApplySpecification<TEntity>(dbContext.Set<TEntity>().AsQueryable(), spec);
    }
}
