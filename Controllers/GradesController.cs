using AcademicManager.Contracts;
using AcademicManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AcademicManager.Controllers;

[Authorize, Route("api/grades")]
public sealed class GradesController(IAcademicService academic) : ApiControllerBase
{
    [HttpGet]
    public Task<PagedResponse<GradeResponse>> Get([FromQuery] PageQuery query, CancellationToken ct)
        => academic.GetGradesAsync(query, ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GradeResponse>> GetById(int id, CancellationToken ct)
    {
        var grade = await academic.GetGradeAsync(id, ct);
        return grade is null ? NotFound() : Ok(grade);
    }

    [Authorize(Roles = Roles.AdminOrTeacher)]
    [HttpPost]
    public async Task<ActionResult<GradeResponse>> Create(GradeRequest request, CancellationToken ct)
    {
        var grade = await academic.CreateGradeAsync(request, ct);
        if (grade is null) return BadRequest(new { message = "El estudiante o profesor seleccionado no existe." });
        return CreatedAtAction(nameof(GetById), new { id = grade.Id }, grade);
    }

    [Authorize(Roles = Roles.AdminOrTeacher)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, GradeRequest request, CancellationToken ct)
        => ToResult(await academic.UpdateGradeAsync(id, request, ct));

    [Authorize(Roles = Roles.AdminOrTeacher)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => ToResult(await academic.DeleteGradeAsync(id, ct));
}
