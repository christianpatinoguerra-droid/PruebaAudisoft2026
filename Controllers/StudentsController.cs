using AcademicManager.Contracts;
using AcademicManager.Models;
using AcademicManager.Repositories;
using AcademicManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Controllers;

[ApiController, Authorize, Route("api/students")]
public sealed class StudentsController(IUnitOfWork unitOfWork, IAcademicService academic) : ControllerBase
{
    [HttpGet]
    public Task<PagedResponse<StudentResponse>> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null) => academic.GetStudentsAsync(Math.Max(1, page), Math.Clamp(pageSize, 1, 100), search);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var student = await unitOfWork.Students.Query().Where(x => x.Id == id).Select(x => new StudentResponse(x.Id, x.Name)).SingleOrDefaultAsync(cancellationToken);
        return student is null ? NotFound() : Ok(student);
    }

    [Authorize(Roles = "Administrator")]
    [HttpPost]
    public async Task<ActionResult<StudentResponse>> Create(StudentRequest request, CancellationToken cancellationToken)
    {
        var student = new Student { Name = request.Name.Trim() };
        await unitOfWork.Students.AddAsync(student, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, new StudentResponse(student.Id, student.Name));
    }

    [Authorize(Roles = "Administrator")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StudentRequest request, CancellationToken cancellationToken)
    {
        var student = await unitOfWork.Students.GetByIdAsync(cancellationToken, id);
        if (student is null) return NotFound();
        student.Name = request.Name.Trim();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = "Administrator")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var student = await unitOfWork.Students.GetByIdAsync(cancellationToken, id);
        if (student is null) return NotFound();
        if (await unitOfWork.Grades.ExistsAsync(x => x.StudentId == id, cancellationToken)) return Conflict(new { message = "No se puede eliminar el estudiante porque tiene notas asociadas." });
        unitOfWork.Students.Remove(student);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
