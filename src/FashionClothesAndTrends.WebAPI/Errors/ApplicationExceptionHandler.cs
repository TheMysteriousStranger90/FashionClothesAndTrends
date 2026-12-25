using System.Data.Common;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.WebAPI.Logging;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.WebAPI.Errors;

/// <summary>
/// The single place where exceptions become HTTP responses. Application exceptions carry their own
/// status, code and client-safe message; anything else is logged and answered with a bare 500.
/// </summary>
public sealed class ApplicationExceptionHandler : IExceptionHandler
{
    // Non-standard but widely used: the client went away, nothing to answer.
    private const int ClientClosedRequest = 499;

    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<ApplicationExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;

    public ApplicationExceptionHandler(IProblemDetailsService problemDetailsService,
        ILogger<ApplicationExceptionHandler> logger, IHostEnvironment environment)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        if (httpContext.RequestAborted.IsCancellationRequested && IsCancellation(exception))
        {
            httpContext.Response.StatusCode = ClientClosedRequest;
            return true;
        }

        var problem = CreateProblem(exception);

        if (problem.Status >= StatusCodes.Status500InternalServerError)
        {
            _logger.UnhandledException(exception);
        }

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problem
        });
    }

    // SqlClient reports a command stopped by its token as a SqlException. Real database errors stay visible:
    // EF Core logs a failed command as an error itself, and a cancelled one only at Debug.
    private static bool IsCancellation(Exception exception) =>
        exception is OperationCanceledException || exception.GetBaseException() is DbException;

    private ProblemDetails CreateProblem(Exception exception)
    {
        switch (exception)
        {
            case CustomException { StatusCode: < System.Net.HttpStatusCode.InternalServerError } expected:
                {
                    var problem = new ProblemDetails
                    {
                        Status = (int)expected.StatusCode,
                        Detail = expected.Message,
                        Extensions = { ["code"] = expected.ErrorCode }
                    };

                    if (expected.ErrorMessages is { Count: > 0 } errors)
                    {
                        problem.Extensions["errors"] = errors;
                    }

                    return problem;
                }

            case DbUpdateConcurrencyException:
                return new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Detail = "The record was changed by someone else. Reload it and try again.",
                    Extensions = { ["code"] = ErrorCodes.StaleVersion }
                };

            default:
                return new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    // Internals stay in the log (correlated by traceId) except during local development.
                    Detail = _environment.IsDevelopment() ? exception.Message : null,
                    Extensions =
                    {
                        ["code"] = exception is CustomException custom ? custom.ErrorCode : ErrorCodes.ServerError
                    }
                };
        }
    }
}
