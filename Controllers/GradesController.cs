using AcademicManager.Contracts;
using AcademicManager.Models;
using AcademicManager.Repositories;
using AcademicManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Controllers;

[ApiController, Authorize, Route("api/grades")]
public sealed class GradesController(IUnitOfWork unitOfWork, IAcademicService academic) : ControllerBase
{
    [HttpGet]
    public Task<PagedResponse<GradeResponse>> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null) => academic.GetGradesAsync(Math.Max(1, page), Math.Clamp(pageSize, 1, 100), search);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GradeResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var grade = await unitOfWork.Grades.Query().Where(x => x.Id == id)
            .Select(x => new GradeResponse(x.Id, x.Name, x.TeacherId, x.Teacher.Name, x.StudentId, x.Student.Name, x.Value))
            .SingleOrDefaultAsync(cancellationToken);
        return grade is null ? NotFound() : Ok(grade);
    }

    [Authorize(Roles = "Administrator,Teacher")]
    [HttpPost]
    public async Task<ActionResult<GradeResponse>> Create(GradeRequest request, CancellationToken cancellationToken)
    {
        if (!await ReferencesExist(request, cancellationToken)) return BadRequest(new { message = "El estudiante o profesor seleccionado no existe." });
        var grade = new Grade { Name = request.Name.Trim(), StudentId = request.StudentId, TeacherId = request.TeacherId, Value = request.Value };
        await unitOfWork.Grades.AddAsync(grade, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        var response = await GetGradeResponse(grade.Id, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = grade.Id }, response);
    }

    [Authorize(Roles = "Administrator,Teacher")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, GradeRequest request, CancellationToken cancellationToken)
    {
        var grade = await unitOfWork.Grades.GetByIdAsync(cancellationToken, id);
        if (grade is null) return NotFound();
        if (!await ReferencesExist(request, cancellationToken)) return BadRequest(new { message = "El estudiante o profesor seleccionado no existe." });
        grade.Name = request.Name.Trim();
        grade.StudentId = request.StudentId;
        grade.TeacherId = request.TeacherId;
        grade.Value = request.Value;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = "Administrator,Teacher")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var grade = await unitOfWork.Grades.GetByIdAsync(cancellationToken, id);
        if (grade is null) return NotFound();
        unitOfWork.Grades.Remove(grade);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private async Task<bool> ReferencesExist(GradeRequest request, CancellationToken cancellationToken) =>
        await unitOfWork.Students.ExistsAsync(x => x.Id == request.StudentId, cancellationToken) &&
        await unitOfWork.Teachers.ExistsAsync(x => x.Id == request.TeacherId, cancellationToken);

    private Task<GradeResponse?> GetGradeResponse(int id, CancellationToken cancellationToken) =>
        unitOfWork.Grades.Query().Where(x => x.Id == id)
            .Select(x => new GradeResponse(x.Id, x.Name, x.TeacherId, x.Teacher.Name, x.StudentId, x.Student.Name, x.Value))
            .SingleOrDefaultAsync(cancellationToken);
}
