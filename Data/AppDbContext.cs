using AcademicManager.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Estudiante");
            entity.Property(x => x.Name).HasColumnName("Nombre");
            entity.HasIndex(x => x.Name).HasDatabaseName("IX_Estudiante_Nombre");
        });
        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.ToTable("Profesor");
            entity.Property(x => x.Name).HasColumnName("Nombre");
            entity.HasIndex(x => x.Name).HasDatabaseName("IX_Profesor_Nombre");
        });
        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Grade>(entity =>
        {
            entity.ToTable("Nota");
            entity.Property(x => x.Name).HasColumnName("Nombre");
            entity.Property(x => x.TeacherId).HasColumnName("IdProfesor");
            entity.Property(x => x.StudentId).HasColumnName("IdEstudiante");
            entity.Property(x => x.Value).HasColumnName("Valor").HasPrecision(4, 2);
            entity.HasOne(x => x.Student).WithMany(x => x.Grades).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_Nota_Estudiante_IdEstudiante");
            entity.HasOne(x => x.Teacher).WithMany(x => x.Grades).HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_Nota_Profesor_IdProfesor");
        });
        modelBuilder.Entity<RefreshToken>().HasIndex(x => x.TokenHash).IsUnique();
        modelBuilder.Entity<RefreshToken>().HasOne(x => x.User).WithMany(x => x.RefreshTokens).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
