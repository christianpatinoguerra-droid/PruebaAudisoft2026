using System.ComponentModel.DataAnnotations;

namespace AcademicManager.Contracts;

public sealed record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);
public sealed record RefreshRequest([Required] string RefreshToken);
public sealed record ChangePasswordRequest([Required] string CurrentPassword, [Required, MinLength(12)] string NewPassword);
public sealed record TokenResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAtUtc, string Email, string Role);
public sealed record StudentRequest([Required, StringLength(120, MinimumLength = 2)] string Name);
public sealed record TeacherRequest([Required, StringLength(120, MinimumLength = 2)] string Name);
public sealed record GradeRequest([Required, StringLength(120, MinimumLength = 2)] string Name, [Range(1, int.MaxValue)] int TeacherId, [Range(1, int.MaxValue)] int StudentId, [Range(0, 5)] decimal Value);
public sealed record StudentResponse(int Id, string Name);
public sealed record TeacherResponse(int Id, string Name);
public sealed record GradeResponse(int Id, string Name, int TeacherId, string TeacherName, int StudentId, string StudentName, decimal Value);
public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);

public sealed record CreateUserRequest([Required, EmailAddress, StringLength(160)] string Email, [Required, MinLength(12)] string Password, [Required] string Role);
public sealed record UpdateUserRoleRequest([Required] string Role);
public sealed record UserAdminResponse(int Id, string Email, string Role, DateTime CreatedAtUtc);
public sealed record DashboardStatsResponse(int Students, int Teachers, int Grades, decimal AverageGrade, int PassingGrades, int FailingGrades, int ExcellentGrades, int ActiveUsers, IReadOnlyList<DashboardGradeItem> RecentGrades, IReadOnlyList<DashboardTopStudent> TopStudents);
public sealed record DashboardGradeItem(string Subject, string Student, string Teacher, decimal Value);
public sealed record DashboardTopStudent(string Name, decimal Average, int Grades);
