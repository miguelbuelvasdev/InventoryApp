using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Backend.Models;

namespace Backend.Middleware;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(
        IWebHostEnvironment env,
        ILogger<GlobalExceptionFilter> logger)
    {
        _env = env;
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, context.Exception.Message);

        var error = new ErrorResponse(
            message: "Ha ocurrido un error al procesar la solicitud.",
            details: context.Exception.Message,
            stackTrace: _env.IsDevelopment() ? context.Exception.StackTrace : null
        );

        context.Result = new ObjectResult(error)
        {
            StatusCode = StatusCodes.Status500InternalServerError
        };
    }
}