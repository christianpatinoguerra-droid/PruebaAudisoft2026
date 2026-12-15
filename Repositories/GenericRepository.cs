using System.Linq.Expressions;
using AcademicManager.Data;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Repositories;

public sealed class GenericRepository<TEntity>(AppDbContext context) : IGenericRepository<TEntity> where TEntity : class
{
    private readonly DbSet<TEntity> _set = context.Set<TEntity>();

    public IQueryable<TEntity> Query(bool tracking = false) => tracking ? _set : _set.AsNoTracking();

    public ValueTask<TEntity?> FindAsync(int id, CancellationToken cancellationToken = default)
        => _set.FindAsync(new object[] { id }, cancellationToken);

    public Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
        => _set.AnyAsync(predicate, cancellationToken);

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        => await _set.AddAsync(entity, cancellationToken);

    public void Remove(TEntity entity) => _set.Remove(entity);
}
