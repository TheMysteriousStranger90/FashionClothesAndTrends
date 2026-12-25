using System.Data.Common;
using System.Net;
using System.Text.Json;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.WebAPI.Errors;
using FashionClothesAndTrends.WebAPI.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace FashionClothesAndTrends.WebAPI.Tests.Errors;

public class ApplicationExceptionHandlerTests
{
    private static (ApplicationExceptionHandler Handler, IServiceProvider Services) CreateHandler(
        string environmentName = "Production")
    {
        var environment = new Mock<IHostEnvironment>();
        environment.SetupGet(e => e.EnvironmentName).Returns(environmentName);

        var services = new ServiceCollection()
            .AddLogging()
            .AddConfiguredProblemDetails()
            .BuildServiceProvider();

        var handler = new ApplicationExceptionHandler(
            services.GetRequiredService<IProblemDetailsService>(),
            NullLogger<ApplicationExceptionHandler>.Instance,
            environment.Object);

        return (handler, services);
    }

    private static DefaultHttpContext CreateHttpContext(IServiceProvider services)
    {
        var context = new DefaultHttpContext { RequestServices = services };
        context.Request.Path = "/api/orders/42";
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<JsonElement> ReadBodyAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        return document.RootElement.Clone();
    }

    [Fact]
    public async Task TryHandleAsync_WithNotFoundException_WritesNotFoundProblemWithCodeAndTraceId()
    {
        var (handler, services) = CreateHandler();
        var context = CreateHttpContext(services);

        var handled = await handler.TryHandleAsync(context, new NotFoundException("Order not found."), default);

        handled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var body = await ReadBodyAsync(context);
        body.GetProperty("status").GetInt32().Should().Be(404);
        body.GetProperty("detail").GetString().Should().Be("Order not found.");
        body.GetProperty("code").GetString().Should().Be(ErrorCodes.NotFound);
        body.GetProperty("instance").GetString().Should().Be("/api/orders/42");
        body.GetProperty("traceId").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task TryHandleAsync_WithBusinessErrorCode_KeepsTheSpecificCode()
    {
        var (handler, services) = CreateHandler();
        var context = CreateHttpContext(services);

        await handler.TryHandleAsync(context,
            new ConflictException("This email is already registered.", "account.email-taken"), default);

        context.Response.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        (await ReadBodyAsync(context)).GetProperty("code").GetString().Should().Be("account.email-taken");
    }

    [Fact]
    public async Task TryHandleAsync_WithErrorMessages_WritesErrorsExtension()
    {
        var (handler, services) = CreateHandler();
        var context = CreateHttpContext(services);
        var exception = new CustomException("Registration failed.", ["Password too short", "Digit required"],
            HttpStatusCode.BadRequest, "account.registration-failed");

        await handler.TryHandleAsync(context, exception, default);

        context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        var errors = (await ReadBodyAsync(context)).GetProperty("errors").EnumerateArray()
            .Select(e => e.GetString()).ToList();
        errors.Should().Equal("Password too short", "Digit required");
    }

    [Fact]
    public async Task TryHandleAsync_WithUnexpectedExceptionInProduction_HidesTheMessage()
    {
        var (handler, services) = CreateHandler("Production");
        var context = CreateHttpContext(services);

        await handler.TryHandleAsync(context, new InvalidOperationException("SQL timeout on server X"), default);

        context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        var body = await ReadBodyAsync(context);
        body.GetProperty("code").GetString().Should().Be(ErrorCodes.ServerError);
        body.ToString().Should().NotContain("SQL timeout");
    }

    [Fact]
    public async Task TryHandleAsync_WithUnexpectedExceptionInDevelopment_ShowsTheMessage()
    {
        var (handler, services) = CreateHandler("Development");
        var context = CreateHttpContext(services);

        await handler.TryHandleAsync(context, new InvalidOperationException("Boom"), default);

        (await ReadBodyAsync(context)).GetProperty("detail").GetString().Should().Be("Boom");
    }

    [Fact]
    public async Task TryHandleAsync_WithInternalServerException_DoesNotLeakItsMessageInProduction()
    {
        var (handler, services) = CreateHandler("Production");
        var context = CreateHttpContext(services);

        await handler.TryHandleAsync(context, new InternalServerException("Failed to save the order."), default);

        context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        (await ReadBodyAsync(context)).TryGetProperty("detail", out _).Should().BeFalse();
    }

    [Fact]
    public async Task TryHandleAsync_WithConcurrencyConflict_ReturnsStaleVersion()
    {
        var (handler, services) = CreateHandler();
        var context = CreateHttpContext(services);

        await handler.TryHandleAsync(context, new DbUpdateConcurrencyException("conflict"), default);

        context.Response.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        (await ReadBodyAsync(context)).GetProperty("code").GetString().Should().Be(ErrorCodes.StaleVersion);
    }

    [Fact]
    public async Task TryHandleAsync_WhenClientAborted_Returns499WithoutBody()
    {
        var (handler, services) = CreateHandler();
        var context = CreateHttpContext(services);
        using var aborted = new CancellationTokenSource();
        await aborted.CancelAsync();
        context.RequestAborted = aborted.Token;

        var handled = await handler.TryHandleAsync(context, new OperationCanceledException(), default);

        handled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(499);
        context.Response.Body.Length.Should().Be(0);
    }

    // SqlClient reports a cancelled command as a DbException rather than an OperationCanceledException.
    [Theory]
    [InlineData(true, 499)]
    [InlineData(false, StatusCodes.Status500InternalServerError)]
    public async Task TryHandleAsync_WithDatabaseException_Is499OnlyWhenTheClientAborted(bool clientAborted,
        int expectedStatus)
    {
        var (handler, services) = CreateHandler();
        var context = CreateHttpContext(services);
        context.RequestAborted = new CancellationToken(canceled: clientAborted);
        var exception = new DbUpdateException("save failed", new CancelledCommandException());

        await handler.TryHandleAsync(context, exception, default);

        context.Response.StatusCode.Should().Be(expectedStatus);
    }

    private sealed class CancelledCommandException() : DbException("Operation cancelled by user.");

    [Fact]
    public async Task CustomizeProblemDetails_ForValidationProblem_UsesValidationFailedCode()
    {
        var (_, services) = CreateHandler();
        var context = CreateHttpContext(services);
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        var problem = new HttpValidationProblemDetails(new Dictionary<string, string[]>
        {
            ["email"] = ["The Email field is required."]
        })
        { Status = 400 };

        await services.GetRequiredService<IProblemDetailsService>().WriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = problem
        });

        var body = await ReadBodyAsync(context);
        body.GetProperty("code").GetString().Should().Be(ErrorCodes.ValidationFailed);
        body.GetProperty("errors").GetProperty("email")[0].GetString().Should().Be("The Email field is required.");
    }
}
