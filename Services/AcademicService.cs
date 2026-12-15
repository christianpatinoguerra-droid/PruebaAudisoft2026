using System.Linq.Expressions;
using AcademicManager.Contracts;
using AcademicManager.Models;
using AcademicManager.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Services;

public enum OperationResult
{
    Success,
    NotFound,
    Conflict,
    InvalidReference
}

public interface IAcademicService
{
    Task<PagedResponse<StudentResponse>> GetStudentsAsync(PageQuery query, CancellationToken ct);
    Task<StudentResponse?> GetStudentAsync(int id, CancellationToken ct);
    Task<StudentResponse> CreateStudentAsync(StudentRequest request, CancellationToken ct);
    Task<OperationResult> UpdateStudentAsync(int id, StudentRequest request, CancellationToken ct);
    Task<OperationResult> DeleteStudentAsync(int id, CancellationToken ct);

    Task<PagedResponse<TeacherResponse>> GetTeachersAsync(PageQuery query, CancellationToken ct);
    Task<TeacherResponse?> GetTeacherAsync(int id, CancellationToken ct);
    Task<TeacherResponse> CreateTeacherAsync(TeacherRequest request, CancellationToken ct);
    Task<OperationResult> UpdateTeacherAsync(int id, TeacherRequest request, CancellationToken ct);
    Task<OperationResult> DeleteTeacherAsync(int id, CancellationToken ct);

    Task<PagedResponse<GradeResponse>> GetGradesAsync(PageQuery query, CancellationToken ct);
    Task<GradeResponse?> GetGradeAsync(int id, CancellationToken ct);
    Task<GradeResponse?> CreateGradeAsync(GradeRequest request, CancellationToken ct);
    Task<OperationResult> UpdateGradeAsync(int id, GradeRequest request, CancellationToken ct);
    Task<OperationResult> DeleteGradeAsync(int id, CancellationToken ct);
}

public sealed class AcademicService(IUnitOfWork unitOfWork) : IAcademicService
{
    private static readonly Expression<Func<Student, StudentResponse>> StudentSelector = x => new StudentResponse(x.Id, x.Name);
    private static readonly Expression<Func<Teacher, TeacherResponse>> TeacherSelector = x => new TeacherResponse(x.Id, x.Name);
    private static readonly Expression<Func<Grade, GradeResponse>> GradeSelector = x =>
        new GradeResponse(x.Id, x.Name, x.TeacherId, x.Teacher.Name, x.StudentId, x.Student.Name, x.Value);

    // Estudiantes

    public Task<PagedResponse<StudentResponse>> GetStudentsAsync(PageQuery query, CancellationToken ct)
    {
        var source = unitOfWork.Students.Query();
        if (query.Term is { } term) source = source.Where(x => x.Name.Contains(term));
        return PageAsync(source.OrderBy(x => x.Name).ThenBy(x => x.Id), StudentSelector, query, ct);
    }

    public Task<StudentResponse?> GetStudentAsync(int id, CancellationToken ct) =>
        unitOfWork.Students.Query().Where(x => x.Id == id).Select(StudentSelector).SingleOrDefaultAsync(ct);

    public async Task<StudentResponse> CreateStudentAsync(StudentRequest request, CancellationToken ct)
    {
        var student = new Student { Name = request.Name.Trim() };
        await unitOfWork.Students.AddAsync(student, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new StudentResponse(student.Id, student.Name);
    }

    public async Task<OperationResult> UpdateStudentAsync(int id, StudentRequest request, CancellationToken ct)
    {
        var student = await unitOfWork.Students.FindAsync(id, ct);
        if (student is null) return OperationResult.NotFound;
        student.Name = request.Name.Trim();
        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Success;
    }

    public async Task<OperationResult> DeleteStudentAsync(int id, CancellationToken ct)
    {
        var student = await unitOfWork.Students.FindAsync(id, ct);
        if (student is null) return OperationResult.NotFound;
        if (await unitOfWork.Grades.ExistsAsync(x => x.StudentId == id, ct)) return OperationResult.Conflict;
        unitOfWork.Students.Remove(student);
        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Success;
    }

    // Profesores

    public Task<PagedResponse<TeacherResponse>> GetTeachersAsync(PageQuery query, CancellationToken ct)
    {
        var source = unitOfWork.Teachers.Query();
        if (query.Term is { } term) source = source.Where(x => x.Name.Contains(term));
        return PageAsync(source.OrderBy(x => x.Name).ThenBy(x => x.Id), TeacherSelector, query, ct);
    }

    public Task<TeacherResponse?> GetTeacherAsync(int id, CancellationToken ct) =>
        unitOfWork.Teachers.Query().Where(x => x.Id == id).Select(TeacherSelector).SingleOrDefaultAsync(ct);

    public async Task<TeacherResponse> CreateTeacherAsync(TeacherRequest request, CancellationToken ct)
    {
        var teacher = new Teacher { Name = request.Name.Trim() };
        await unitOfWork.Teachers.AddAsync(teacher, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new TeacherResponse(teacher.Id, teacher.Name);
    }

    public async Task<OperationResult> UpdateTeacherAsync(int id, TeacherRequest request, CancellationToken ct)
    {
        var teacher = await unitOfWork.Teachers.FindAsync(id, ct);
        if (teacher is null) return OperationResult.NotFound;
        teacher.Name = request.Name.Trim();
        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Success;
    }

    public async Task<OperationResult> DeleteTeacherAsync(int id, CancellationToken ct)
    {
        var teacher = await unitOfWork.Teachers.FindAsync(id, ct);
        if (teacher is null) return OperationResult.NotFound;
        if (await unitOfWork.Grades.ExistsAsync(x => x.TeacherId == id, ct)) return OperationResult.Conflict;
        unitOfWork.Teachers.Remove(teacher);
        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Success;
    }

    // Notas

    public Task<PagedResponse<GradeResponse>> GetGradesAsync(PageQuery query, CancellationToken ct)
    {
        var source = unitOfWork.Grades.Query();
        if (query.Term is { } term)
        {
            source = source.Where(x => x.Name.Contains(term)
                || x.Student.Name.Contains(term)
                || x.Teacher.Name.Contains(term));
        }
        return PageAsync(source.OrderBy(x => x.Name).ThenBy(x => x.Id), GradeSelector, query, ct);
    }

    public Task<GradeResponse?> GetGradeAsync(int id, CancellationToken ct) =>
        unitOfWork.Grades.Query().Where(x => x.Id == id).Select(GradeSelector).SingleOrDefaultAsync(ct);

    public async Task<GradeResponse?> CreateGradeAsync(GradeRequest request, CancellationToken ct)
    {
        var student = await unitOfWork.Students.FindAsync(request.StudentId, ct);
        var teacher = await unitOfWork.Teachers.FindAsync(request.TeacherId, ct);
        if (student is null || teacher is null) return null;

        var grade = new Grade
        {
            Name = request.Name.Trim(),
            StudentId = student.Id,
            TeacherId = teacher.Id,
            Value = request.Value
        };
        await unitOfWork.Grades.AddAsync(grade, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new GradeResponse(grade.Id, grade.Name, teacher.Id, teacher.Name, student.Id, student.Name, grade.Value);
    }

    public async Task<OperationResult> UpdateGradeAsync(int id, GradeRequest request, CancellationToken ct)
    {
        var grade = await unitOfWork.Grades.FindAsync(id, ct);
        if (grade is null) return OperationResult.NotFound;

        var referencesExist = await unitOfWork.Students.ExistsAsync(x => x.Id == request.StudentId, ct)
            && await unitOfWork.Teachers.ExistsAsync(x => x.Id == request.TeacherId, ct);
        if (!referencesExist) return OperationResult.InvalidReference;

        grade.Name = request.Name.Trim();
        grade.StudentId = request.StudentId;
        grade.TeacherId = request.TeacherId;
        grade.Value = request.Value;
        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Success;
    }

    public async Task<OperationResult> DeleteGradeAsync(int id, CancellationToken ct)
    {
        var grade = await unitOfWork.Grades.FindAsync(id, ct);
        if (grade is null) return OperationResult.NotFound;
        unitOfWork.Grades.Remove(grade);
        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Success;
    }

    private static async Task<PagedResponse<TResponse>> PageAsync<TEntity, TResponse>(
        IOrderedQueryable<TEntity> ordered,
        Expression<Func<TEntity, TResponse>> selector,
        PageQuery query,
        CancellationToken ct)
    {
        var total = await ordered.CountAsync(ct);
        var items = await ordered
            .Skip((query.CurrentPage - 1) * query.Size)
            .Take(query.Size)
            .Select(selector)
            .ToListAsync(ct);
        var pages = (int)Math.Ceiling(total / (double)query.Size);
        return new PagedResponse<TResponse>(items, query.CurrentPage, query.Size, total, pages);
    }
}
