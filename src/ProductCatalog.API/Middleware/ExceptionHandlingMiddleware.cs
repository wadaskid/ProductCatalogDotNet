using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Domain.Exceptions;
using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace ProductCatalog.API.Middleware;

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
            _logger.LogError(ex, "An unhandled exception has occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var result = string.Empty;

        switch (exception)
        {
            case InsufficientStockException:
                code = HttpStatusCode.BadRequest;
                break;
            case KeyNotFoundException:
                code = HttpStatusCode.NotFound;
                break;
            case ConcurrencyException:
                code = HttpStatusCode.Conflict;
                // Custom message for concurrency
                exception = new Exception("The data you are trying to update has been modified by another user. Please try again.");
                break;
            // Add more cases as needed
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)code;

        var problemDetails = new ProblemDetails
        {
            Status = (int)code,
            Title = "An error occurred while processing your request.",
            Detail = exception.Message,
            Instance = context.Request.Path
        };

        result = JsonSerializer.Serialize(problemDetails);
        return context.Response.WriteAsync(result);
    }
}
