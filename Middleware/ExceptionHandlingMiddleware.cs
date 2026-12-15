using System.Net;
using System.Text.Json;

namespace AcademicManager.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            var traceId = context.TraceIdentifier;
            logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", traceId);
            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/problem+json";
            var problem = new
            {
                type = "https://httpstatuses.com/500",
                title = "Se produjo un error interno.",
                status = 500,
                traceId,
                detail = environment.IsDevelopment() ? exception.Message : null
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}
