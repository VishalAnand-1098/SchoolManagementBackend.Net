using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Domain.Exceptions;

namespace SchoolManagement.API.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex, logger);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception, ILogger logger)
    {
        var statusCode = exception switch
        {
            AppException appEx => appEx.StatusCode,
            ValidationException => (int)HttpStatusCode.BadRequest,
            DbUpdateException => (int)HttpStatusCode.Conflict,
            _ => (int)HttpStatusCode.InternalServerError
        };

        logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var response = exception switch
        {
            AppException => ApiResponse.Fail(exception.Message),
            DbUpdateException => ApiResponse.Fail(
                "The record could not be saved. A record with the same unique value may already exist."),
            _ => ApiResponse.Fail("An unexpected error occurred.")
        };

        if (exception is ValidationException validationException)
        {
            response = ApiResponse.Fail(
                "Validation failed.",
                validationException.Errors.Select(e => e.ErrorMessage));
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
