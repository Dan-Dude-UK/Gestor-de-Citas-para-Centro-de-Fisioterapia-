using Fisioterapia.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Fisioterapia.Api.Middleware;

// Convierte las excepciones de negocio en respuestas HTTP claras
public class ManejadorErrores : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        int codigo;
        switch (exception)
        {
            case NoEncontradoException: codigo = StatusCodes.Status404NotFound; break;
            case ReglaNegocioException: codigo = StatusCodes.Status409Conflict; break;
            default: return false;
        }

        context.Response.StatusCode = codigo;
        await context.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = codigo, Title = exception.Message }, ct);
        return true;
    }
}
