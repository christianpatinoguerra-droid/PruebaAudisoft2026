using AcademicManager.Data;
using AcademicManager.Models;

namespace AcademicManager.Repositories;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public IGenericRepository<Student> Students { get; } = new GenericRepository<Student>(context);
    public IGenericRepository<Teacher> Teachers { get; } = new GenericRepository<Teacher>(context);
    public IGenericRepository<Grade> Grades { get; } = new GenericRepository<Grade>(context);
    public IGenericRepository<User> Users { get; } = new GenericRepository<User>(context);
    public IGenericRepository<RefreshToken> RefreshTokens { get; } = new GenericRepository<RefreshToken>(context);
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}
