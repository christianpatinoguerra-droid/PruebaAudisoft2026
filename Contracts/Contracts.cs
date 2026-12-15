using System.ComponentModel.DataAnnotations;

namespace AcademicManager.Contracts;

public static class Roles
{
    public const string Administrator = "Administrator";
    public const string Teacher = "Teacher";
    public const string Viewer = "Viewer";
    public const string AdminOrTeacher = Administrator + "," + Teacher;

    public static string? Normalize(string? role) => role?.Trim().ToLowerInvariant() switch
    {
        "administrator" or "admin" or "administrador" => Administrator,
        "teacher" or "profesor" => Teacher,
        "viewer" or "consulta" => Viewer,
        _ => null
    };

    public static string Label(string? role) => role switch
    {
        Administrator => "Administrador",
        Teacher => "Profesor",
        Viewer => "Consulta",
        _ => "Usuario"
    };
}

public sealed class PageQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }

    public int CurrentPage => Math.Max(1, Page);
    public int Size => Math.Clamp(PageSize, 1, 100);
    public string? Term => string.IsNullOrWhiteSpace(Search) ? null : Search.Trim();
}

public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);

public sealed record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);
public sealed record RefreshRequest([Required] string RefreshToken);
public sealed record ChangePasswordRequest([Required] string CurrentPassword, [Required, MinLength(12)] string NewPassword);
public sealed record TokenResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAtUtc, string Email, string Role);

public sealed record StudentRequest([Required, StringLength(120, MinimumLength = 2)] string Name);
public sealed record TeacherRequest([Required, StringLength(120, MinimumLength = 2)] string Name);
public sealed record GradeRequest(
    [Required, StringLength(120, MinimumLength = 2)] string Name,
    [Range(1, int.MaxValue)] int TeacherId,
    [Range(1, int.MaxValue)] int StudentId,
    [Range(0, 5)] decimal Value);

public sealed record StudentResponse(int Id, string Name);
public sealed record TeacherResponse(int Id, string Name);
public sealed record GradeResponse(int Id, string Name, int TeacherId, string TeacherName, int StudentId, string StudentName, decimal Value);

public sealed record CreateUserRequest([Required, EmailAddress, StringLength(160)] string Email, [Required, MinLength(12)] string Password, [Required] string Role);
public sealed record UpdateUserRoleRequest([Required] string Role);
public sealed record UserAdminResponse(int Id, string Email, string Role, DateTime CreatedAtUtc);
