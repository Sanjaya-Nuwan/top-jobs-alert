using System.Net;
using System.Text.Json;
using FluentValidation;

namespace TopJobsAlert.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = exception switch
        {
            ValidationException => HttpStatusCode.BadRequest,
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,
            InvalidOperationException => HttpStatusCode.Conflict,
            _ => HttpStatusCode.InternalServerError
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        object response = exception switch
        {
            ValidationException validationEx => new
            {
                message = "Validation failed.",
                errors = validationEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
            },
            UnauthorizedAccessException ex => new { message = ex.Message, error = "Unauthorized" },
            InvalidOperationException ex => new { message = ex.Message, error = ex.Message },
            _ => new { message = "An unexpected error occurred", error = "An unexpected error occurred" }
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
