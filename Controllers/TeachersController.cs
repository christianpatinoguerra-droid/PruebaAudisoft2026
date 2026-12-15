using AcademicManager.Contracts;
using AcademicManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AcademicManager.Controllers;

[Authorize, Route("api/teachers")]
public sealed class TeachersController(IAcademicService academic) : ApiControllerBase
{
    [HttpGet]
    public Task<PagedResponse<TeacherResponse>> Get([FromQuery] PageQuery query, CancellationToken ct)
        => academic.GetTeachersAsync(query, ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeacherResponse>> GetById(int id, CancellationToken ct)
    {
        var teacher = await academic.GetTeacherAsync(id, ct);
        return teacher is null ? NotFound() : Ok(teacher);
    }

    [Authorize(Roles = Roles.Administrator)]
    [HttpPost]
    public async Task<ActionResult<TeacherResponse>> Create(TeacherRequest request, CancellationToken ct)
    {
        var teacher = await academic.CreateTeacherAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = teacher.Id }, teacher);
    }

    [Authorize(Roles = Roles.Administrator)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TeacherRequest request, CancellationToken ct)
        => ToResult(await academic.UpdateTeacherAsync(id, request, ct));

    [Authorize(Roles = Roles.Administrator)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => ToResult(await academic.DeleteTeacherAsync(id, ct), "No se puede eliminar el profesor porque tiene notas asociadas.");
}
