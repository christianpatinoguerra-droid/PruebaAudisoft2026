using AcademicManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace AcademicManager.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult ToResult(OperationResult result, string conflictMessage = "La operación entra en conflicto con datos existentes.") =>
        result switch
        {
            OperationResult.Success => NoContent(),
            OperationResult.NotFound => NotFound(),
            OperationResult.Conflict => Conflict(new { message = conflictMessage }),
            OperationResult.InvalidReference => BadRequest(new { message = "El estudiante o profesor seleccionado no existe." }),
            _ => BadRequest()
        };
}
