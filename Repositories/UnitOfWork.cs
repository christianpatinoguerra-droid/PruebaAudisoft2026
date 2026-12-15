using AcademicManager.Data;
using AcademicManager.Models;

namespace AcademicManager.Repositories;

public interface IUnitOfWork
{
    IGenericRepository<Student> Students { get; }
    IGenericRepository<Teacher> Teachers { get; }
    IGenericRepository<Grade> Grades { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public IGenericRepository<Student> Students { get; } = new GenericRepository<Student>(context);
    public IGenericRepository<Teacher> Teachers { get; } = new GenericRepository<Teacher>(context);
    public IGenericRepository<Grade> Grades { get; } = new GenericRepository<Grade>(context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
