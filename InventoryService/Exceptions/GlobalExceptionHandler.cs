using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Exceptions;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, code) = exception switch
        {
            DomainException domainException => (domainException.StatusCode, domainException.ErrorCode),
            InvalidOperationException => (400, "Error de consulta"),
            ArgumentException => (400, "Error de request data"),
            _ => (500, "Error interno de servidor")
        };

        var problem = new ProblemDetails
        {
            Status = status,
            Title = code,
            Detail = exception.Message,
            Instance = httpContext.Request.Path
        };
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        _logger.LogError(exception, "Logging Exception {Exception}", exception);

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
