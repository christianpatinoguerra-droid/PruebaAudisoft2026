using System.ComponentModel.DataAnnotations;
using AcademicManager.Contracts;

namespace AcademicManager.Models;

public sealed class Student
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
}

public sealed class Teacher
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
}

public sealed class Grade
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    public int TeacherId { get; set; }
    public int StudentId { get; set; }
    public decimal Value { get; set; }
    public Teacher Teacher { get; set; } = null!;
    public Student Student { get; set; } = null!;
}

public sealed class User
{
    public int Id { get; set; }
    [Required, MaxLength(160)] public string Email { get; set; } = string.Empty;
    [Required] public string PasswordHash { get; set; } = string.Empty;
    [Required, MaxLength(40)] public string Role { get; set; } = Roles.Viewer;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}

public sealed class RefreshToken
{
    public int Id { get; set; }
    [Required] public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAtUtc { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
