using System.Linq.Expressions;
using AcademicManager.Data;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Repositories;

public sealed class GenericRepository<TEntity>(AppDbContext context) : IGenericRepository<TEntity> where TEntity : class
{
    private readonly DbSet<TEntity> _set = context.Set<TEntity>();

    public IQueryable<TEntity> Query(bool tracking = false) => tracking ? _set : _set.AsNoTracking();
    public Task<TEntity?> GetByIdAsync(CancellationToken cancellationToken, params object[] keys) => _set.FindAsync(keys, cancellationToken).AsTask();
    public Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) => _set.AnyAsync(predicate, cancellationToken);
    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) => _set.AddAsync(entity, cancellationToken).AsTask();
    public void Update(TEntity entity) => _set.Update(entity);
    public void Remove(TEntity entity) => _set.Remove(entity);
}
