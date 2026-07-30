using GymTracker.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(
                context,
                exception);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        ProblemDetails problemDetails =
            exception switch
            {
                ConflictException conflictException =>
                    CreateProblemDetails(
                        context,
                        StatusCodes.Status409Conflict,
                        "Conflict",
                        conflictException.Message),

                UnauthorizedException unauthorizedException =>
                    CreateProblemDetails(
                        context,
                        StatusCodes.Status401Unauthorized,
                        "Unauthorized",
                        unauthorizedException.Message),

                NotFoundException notFoundException =>
                    CreateProblemDetails(
                        context,
                        StatusCodes.Status404NotFound,
                        "Resource not found",
                        notFoundException.Message),

                RequestValidationException validationException =>
                    CreateValidationProblemDetails(
                        context,
                        validationException),

                _ => CreateProblemDetails(
                    context,
                    StatusCodes.Status500InternalServerError,
                    "Internal server error",
                    "An unexpected error occurred."),
            };

        if (problemDetails.Status >= 500)
        {
            logger.LogError(
                exception,
                "An unhandled exception occurred while processing {Method} {Path}.",
                context.Request.Method,
                context.Request.Path);
        }
        else
        {
            logger.LogWarning(
                exception,
                "A request failed with status code {StatusCode} while processing {Method} {Path}.",
                problemDetails.Status,
                context.Request.Method,
                context.Request.Path);
        }

        context.Response.StatusCode =
            problemDetails.Status
            ?? StatusCodes.Status500InternalServerError;

        context.Response.ContentType =
            "application/problem+json";

        await context.Response.WriteAsJsonAsync(
            problemDetails);
    }

    private static ProblemDetails CreateProblemDetails(
        HttpContext context,
        int status,
        string title,
        string detail)
    {
        return new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path,
            Extensions =
            {
                ["traceId"] = context.TraceIdentifier,
            },
        };
    }

    private static ProblemDetails CreateValidationProblemDetails(
        HttpContext context,
        RequestValidationException exception)
    {
        ProblemDetails problemDetails =
            CreateProblemDetails(
                context,
                StatusCodes.Status400BadRequest,
                "Validation failed",
                exception.Message);

        problemDetails.Extensions["errors"] =
            exception.Errors;

        return problemDetails;
    }
}
