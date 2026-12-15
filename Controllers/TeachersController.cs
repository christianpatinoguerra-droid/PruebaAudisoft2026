using AcademicManager.Contracts;
using AcademicManager.Models;
using AcademicManager.Repositories;
using AcademicManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Controllers;

[ApiController, Authorize, Route("api/teachers")]
public sealed class TeachersController(IUnitOfWork unitOfWork, IAcademicService academic) : ControllerBase
{
    [HttpGet]
    public Task<PagedResponse<TeacherResponse>> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null) => academic.GetTeachersAsync(Math.Max(1, page), Math.Clamp(pageSize, 1, 100), search);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeacherResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var teacher = await unitOfWork.Teachers.Query().Where(x => x.Id == id).Select(x => new TeacherResponse(x.Id, x.Name)).SingleOrDefaultAsync(cancellationToken);
        return teacher is null ? NotFound() : Ok(teacher);
    }

    [Authorize(Roles = "Administrator")]
    [HttpPost]
    public async Task<ActionResult<TeacherResponse>> Create(TeacherRequest request, CancellationToken cancellationToken)
    {
        var teacher = new Teacher { Name = request.Name.Trim() };
        await unitOfWork.Teachers.AddAsync(teacher, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = teacher.Id }, new TeacherResponse(teacher.Id, teacher.Name));
    }

    [Authorize(Roles = "Administrator")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TeacherRequest request, CancellationToken cancellationToken)
    {
        var teacher = await unitOfWork.Teachers.GetByIdAsync(cancellationToken, id);
        if (teacher is null) return NotFound();
        teacher.Name = request.Name.Trim();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = "Administrator")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var teacher = await unitOfWork.Teachers.GetByIdAsync(cancellationToken, id);
        if (teacher is null) return NotFound();
        if (await unitOfWork.Grades.ExistsAsync(x => x.TeacherId == id, cancellationToken)) return Conflict(new { message = "No se puede eliminar el profesor porque tiene notas asociadas." });
        unitOfWork.Teachers.Remove(teacher);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
