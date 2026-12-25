using System.Net;
using FashionClothesAndTrends.WebAPI.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FashionClothesAndTrends.WebAPI.Tests.Security;

/// <summary>TLS ends at nginx, so the API must believe nginx about the scheme and the caller, and nobody else.</summary>
public sealed class ForwardedHeadersTests : IAsyncLifetime
{
    private const string Nginx = "172.30.0.5";
    private const string Shopper = "203.0.113.7";

    private WebApplication _app = null!;

    public Task InitializeAsync() => StartAsync(new() { ["ForwardedHeaders:KnownNetworks:0"] = "172.30.0.0/24" });

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Request_FromTheTrustedProxy_TakesSchemeAndClientAddressFromItsHeaders()
    {
        var context = await SendAsync(Nginx, "/api/clothing", forwardedFor: Shopper, forwardedProto: "https");

        context.Response.StatusCode.Should().Be(StatusCodes.Status200OK);
        context.Request.Scheme.Should().Be("https");
        context.Connection.RemoteIpAddress.Should().Be(IPAddress.Parse(Shopper));
    }

    [Fact]
    public async Task Request_FromTheTrustedProxyOnADualStackSocket_IsRecognized()
    {
        var context = await SendAsync($"::ffff:{Nginx}", "/api/clothing", forwardedFor: Shopper,
            forwardedProto: "https");

        context.Request.Scheme.Should().Be("https");
    }

    [Fact]
    public async Task Request_FromAnUnknownAddress_CannotSpoofItsSchemeOrAddress()
    {
        var context = await SendAsync("198.51.100.9", "/health", forwardedFor: Shopper, forwardedProto: "https");

        context.Request.Scheme.Should().Be("http");
        context.Connection.RemoteIpAddress.Should().Be(IPAddress.Parse("198.51.100.9"));
    }

    [Fact]
    public async Task Request_WithAChainAddedByTheClient_UsesOnlyTheEntryAddedByTheProxy()
    {
        var context = await SendAsync(Nginx, "/api/clothing", forwardedFor: $"10.1.1.1, {Shopper}",
            forwardedProto: "https");

        context.Connection.RemoteIpAddress.Should().Be(IPAddress.Parse(Shopper));
    }

    [Fact]
    public async Task Request_WithoutConfiguredNetworks_TrustsLoopbackOnly()
    {
        await _app.DisposeAsync();
        await StartAsync([]);

        var fromNginx = await SendAsync(Nginx, "/health", forwardedFor: Shopper, forwardedProto: "https");
        var fromLoopback = await SendAsync("127.0.0.1", "/health", forwardedFor: Shopper, forwardedProto: "https");

        fromNginx.Request.Scheme.Should().Be("http");
        fromLoopback.Request.Scheme.Should().Be("https");
    }

    [Theory]
    [InlineData("/api/clothing", StatusCodes.Status307TemporaryRedirect)]
    [InlineData("/health", StatusCodes.Status200OK)]
    [InlineData("/health/ready", StatusCodes.Status200OK)]
    [InlineData("/metrics", StatusCodes.Status200OK)]
    public async Task PlainHttp_IsRedirectedExceptForInternalProbes(string path, int expectedStatus)
    {
        var context = await SendAsync(Nginx, path);

        context.Response.StatusCode.Should().Be(expectedStatus);
    }

    [Fact]
    public async Task Hsts_OnHttpsBehindTheProxy_IsSentOnceWithoutPreload()
    {
        var context = await SendAsync(Nginx, "/api/clothing", forwardedFor: Shopper, forwardedProto: "https");

        context.Response.Headers.StrictTransportSecurity.Should().Equal("max-age=31536000; includeSubDomains");
    }

    private async Task StartAsync(Dictionary<string, string?> settings)
    {
        settings["HTTPS_PORT"] = "443";
        settings["Cors:AllowedOrigins:0"] = "https://shop.test";

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production" });
        builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        builder.Configuration.Sources.Clear();
        builder.Configuration.AddInMemoryCollection(settings);
        builder.Services.AddConfiguredForwardedHeaders(builder.Configuration);
        builder.Services.AddConfiguredHsts();

        _app = builder.Build();
        // The same order as in Program.cs.
        _app.UseForwardedHeaders();
        _app.UseHsts();
        _app.UseConfiguredHttpsRedirection();
        _app.UseConfiguredSecurityHeaders(_app.Configuration);
        _app.Run(_ => Task.CompletedTask);
        await _app.StartAsync();
    }

    private Task<HttpContext> SendAsync(string remoteAddress, string path, string? forwardedFor = null,
        string? forwardedProto = null) =>
        _app.GetTestServer().SendAsync(context =>
        {
            context.Connection.RemoteIpAddress = IPAddress.Parse(remoteAddress);
            context.Request.Method = HttpMethods.Get;
            context.Request.Scheme = "http";
            context.Request.Host = new HostString("shop.test");
            context.Request.Path = path;
            if (forwardedFor is not null) context.Request.Headers["X-Forwarded-For"] = forwardedFor;
            if (forwardedProto is not null) context.Request.Headers["X-Forwarded-Proto"] = forwardedProto;
        });
}
