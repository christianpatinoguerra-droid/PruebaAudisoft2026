
using AcademicManager.Contracts;
using AcademicManager.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Controllers;

[ApiController, Authorize, Route("api/analytics")]
public sealed class AnalyticsController(AppDbContext db) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardStatsResponse>> Dashboard()
    {
        var students = await db.Students.CountAsync();
        var teachers = await db.Teachers.CountAsync();
        var grades = await db.Grades.CountAsync();

        var average = grades == 0
            ? 0
            : await db.Grades.AverageAsync(x => x.Value);

        var passed = await db.Grades.CountAsync(x => x.Value >= 3.0m);
        var failed = await db.Grades.CountAsync(x => x.Value < 3.0m);
        var excellent = await db.Grades.CountAsync(x => x.Value >= 4.5m);

        var recent = await db.Grades
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .Take(6)
            .Select(x => new DashboardGradeItem(
                x.Name,
                x.Student.Name,
                x.Teacher.Name,
                x.Value))
            .ToListAsync();

        var topRows = await (
            from grade in db.Grades.AsNoTracking()
            join student in db.Students.AsNoTracking()
                on grade.StudentId equals student.Id
            group grade by new
            {
                student.Id,
                student.Name
            }
            into grouped
            select new
            {
                Name = grouped.Key.Name,
                Average = grouped.Average(x => x.Value),
                Count = grouped.Count()
            }
        )
        .OrderByDescending(x => x.Average)
        .Take(5)
        .ToListAsync();

        var top = topRows
            .Select(x => new DashboardTopStudent(x.Name, x.Average, x.Count))
            .ToList();

        return Ok(new DashboardStatsResponse(
            students,
            teachers,
            grades,
            decimal.Round(average, 2),
            passed,
            failed,
            excellent,
            await db.Users.CountAsync(),
            recent,
            top));
    }
}
