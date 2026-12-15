using AcademicManager.Contracts;
using AcademicManager.Repositories;
using AcademicManager.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Services;

public interface IAcademicService
{
    Task<PagedResponse<StudentResponse>> GetStudentsAsync(int page, int pageSize, string? search);
    Task<PagedResponse<TeacherResponse>> GetTeachersAsync(int page, int pageSize, string? search);
    Task<PagedResponse<GradeResponse>> GetGradesAsync(int page, int pageSize, string? search);
}

public sealed class AcademicService(IUnitOfWork unitOfWork) : IAcademicService
{
    public async Task<PagedResponse<StudentResponse>> GetStudentsAsync(int page, int pageSize, string? search)
    {
        var query = unitOfWork.Students.Query();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search));
        var count = await query.CountAsync();
        var items = await query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize).Select(x => new StudentResponse(x.Id, x.Name)).ToListAsync();
        return Page(items, page, pageSize, count);
    }

    public async Task<PagedResponse<TeacherResponse>> GetTeachersAsync(int page, int pageSize, string? search)
    {
        var query = unitOfWork.Teachers.Query();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search));
        var count = await query.CountAsync();
        var items = await query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize).Select(x => new TeacherResponse(x.Id, x.Name)).ToListAsync();
        return Page(items, page, pageSize, count);
    }

    public async Task<PagedResponse<GradeResponse>> GetGradesAsync(int page, int pageSize, string? search)
    {
        IQueryable<Grade> query = unitOfWork.Grades.Query()
            .Include(x => x.Student)
            .Include(x => x.Teacher);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.Contains(search) ||
                x.Student.Name.Contains(search) ||
                x.Teacher.Name.Contains(search));
        }

        var count = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new GradeResponse(
                x.Id,
                x.Name,
                x.TeacherId,
                x.Teacher.Name,
                x.StudentId,
                x.Student.Name,
                x.Value))
            .ToListAsync();

        return Page(items, page, pageSize, count);
    }

    private static PagedResponse<T> Page<T>(IReadOnlyList<T> items, int page, int size, int count) => new(items, page, size, count, (int)Math.Ceiling(count / (double)size));
}
