using AcademicManager.Contracts;
using AcademicManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AcademicManager.Controllers;

[Authorize, Route("api/students")]
public sealed class StudentsController(IAcademicService academic) : ApiControllerBase
{
    [HttpGet]
    public Task<PagedResponse<StudentResponse>> Get([FromQuery] PageQuery query, CancellationToken ct)
        => academic.GetStudentsAsync(query, ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponse>> GetById(int id, CancellationToken ct)
    {
        var student = await academic.GetStudentAsync(id, ct);
        return student is null ? NotFound() : Ok(student);
    }

    [Authorize(Roles = Roles.Administrator)]
    [HttpPost]
    public async Task<ActionResult<StudentResponse>> Create(StudentRequest request, CancellationToken ct)
    {
        var student = await academic.CreateStudentAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [Authorize(Roles = Roles.Administrator)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StudentRequest request, CancellationToken ct)
        => ToResult(await academic.UpdateStudentAsync(id, request, ct));

    [Authorize(Roles = Roles.Administrator)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => ToResult(await academic.DeleteStudentAsync(id, ct), "No se puede eliminar el estudiante porque tiene notas asociadas.");
}
