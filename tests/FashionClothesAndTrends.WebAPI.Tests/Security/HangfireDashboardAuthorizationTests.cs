using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Controllers;
using FashionClothesAndTrends.WebAPI.Extensions;
using FashionClothesAndTrends.WebAPI.Security;
using FluentAssertions;
using Hangfire;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Moq;
using System.IdentityModel.Tokens.Jwt;

namespace FashionClothesAndTrends.WebAPI.Tests.Security;

/// <summary>
/// Runs the real authentication, authorization and dashboard wiring in memory. A dashboard stylesheet stands in
/// for its pages: it goes through the same endpoint but needs no job storage.
/// </summary>
public sealed class HangfireDashboardAuthorizationTests : IAsyncLifetime
{
    private const string DashboardAsset = "/jobs/css1";
    private const string SessionUrl = "/api/admin/jobs-session";
    private const string TokenKey = "test-signing-key-test-signing-key-test-signing-key-test-signing-key";

    private WebApplication _app = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production" });
        builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        builder.Configuration.Sources.Clear();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Token:Key"] = TokenKey,
            ["Token:Issuer"] = "https://shop.test",
            ["Token:Audience"] = "https://shop.test",
            ["Cors:AllowedOrigins:0"] = "https://shop.test",
            // Low enough that repeated dashboard requests would be rejected if the limit applied to them.
            ["RateLimiting:Global:PermitLimit"] = "3"
        });

        builder.Services.AddControllers().AddApplicationPart(typeof(AdminController).Assembly);
        builder.Services.AddSingleton(Mock.Of<IAdminService>());
        builder.Services.AddIdentityServices(builder.Configuration);
        builder.Services.AddConfiguredProblemDetails();
        builder.Services.AddConfiguredCors(builder.Configuration, builder.Environment);
        builder.Services.AddConfiguredRateLimiting(builder.Configuration);
        builder.Services.AddConfiguredApiVersioning();
        builder.Services.AddResponseCaching();
        builder.Services.AddHangfire(config => config.UseStorage(Mock.Of<JobStorage>()));

        _app = builder.Build();
        _app.UseConfiguredRequestPipeline(_app.Configuration, _app.Environment);
        _app.MapConfiguredHangfireDashboard();
        _app.MapControllers();
        await _app.StartAsync();

        _client = _app.GetTestClient();
        _client.BaseAddress = new Uri("https://shop.test");
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
    }

    [Fact]
    public async Task Dashboard_WithoutCookie_Returns401()
    {
        var response = await _client.GetAsync("/jobs");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        response.Headers.Location.Should().BeNull("there is no login page to redirect to");
    }

    [Fact]
    public async Task Dashboard_WithAdministratorJwtButNoCookie_Returns401()
    {
        var response = await SendAsync(HttpMethod.Get, DashboardAsset, jwt: CreateJwt("Administrator"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Dashboard_WithCookieOfNonAdministrator_Returns403()
    {
        var response = await SendAsync(HttpMethod.Get, DashboardAsset, cookie: ForgeCookieFor("Buyer"));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Dashboard_WithExpiredAdministratorCookie_Returns401()
    {
        var cookie = ForgeCookieFor("Administrator", issued: DateTimeOffset.UtcNow.AddHours(-2));

        var response = await SendAsync(HttpMethod.Get, DashboardAsset, cookie: cookie);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Dashboard_AfterAdministratorOpensASession_Returns200AndIsNotRateLimited()
    {
        var session = await SendAsync(HttpMethod.Post, SessionUrl, jwt: CreateJwt("Administrator"));
        var cookie = SessionCookie(session);

        for (var request = 0; request < 5; request++)
        {
            var response = await SendAsync(HttpMethod.Get, DashboardAsset, cookie: $"{cookie.Name}={cookie.Value}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }

    [Fact]
    public async Task OpenJobsSession_ForAdministrator_SetsACookieLimitedToTheDashboard()
    {
        var response = await SendAsync(HttpMethod.Post, SessionUrl, jwt: CreateJwt("Administrator"));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var cookie = SessionCookie(response);
        cookie.Path.Value.Should().Be("/jobs");
        cookie.HttpOnly.Should().BeTrue();
        cookie.Secure.Should().BeTrue();
        cookie.SameSite.Should().Be(Microsoft.Net.Http.Headers.SameSiteMode.Strict);
        cookie.Expires.Should().BeNull("it ends with the browser session");
    }

    [Theory]
    [InlineData("Buyer", HttpStatusCode.Forbidden)]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    public async Task OpenJobsSession_ForAnyoneElse_IsRefusedWithoutACookie(string? role, HttpStatusCode expected)
    {
        var response = await SendAsync(HttpMethod.Post, SessionUrl, jwt: role is null ? null : CreateJwt(role));

        response.StatusCode.Should().Be(expected);
        response.Headers.Contains(HeaderNames.SetCookie).Should().BeFalse();
    }

    [Fact]
    public async Task CloseJobsSession_ExpiresTheCookieOnTheSamePath()
    {
        var response = await SendAsync(HttpMethod.Delete, SessionUrl, jwt: CreateJwt("Administrator"));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var cookie = SessionCookie(response);
        cookie.Path.Value.Should().Be("/jobs");
        cookie.Expires.Should().BeBefore(DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task Api_WithDashboardCookieButNoJwt_Returns401()
    {
        var response = await SendAsync(HttpMethod.Get, "/api/admin/roles", cookie: ForgeCookieFor("Administrator"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("/jobs", true)]
    [InlineData("/api/admin/roles", false)]
    public async Task ContentSecurityPolicy_AllowsInlineStylesOnlyOnTheDashboard(string url, bool allowed)
    {
        var response = await _client.GetAsync(url);

        var policy = response.Headers.GetValues(HeaderNames.ContentSecurityPolicy).Single();
        policy.Contains("style-src 'self' 'unsafe-inline'").Should().Be(allowed);
        policy.Should().NotContain("script-src");
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, string? jwt = null,
        string? cookie = null)
    {
        using var request = new HttpRequestMessage(method, url);
        if (jwt is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
        if (cookie is not null) request.Headers.Add(HeaderNames.Cookie, cookie);
        return await _client.SendAsync(request);
    }

    private static Microsoft.Net.Http.Headers.SetCookieHeaderValue SessionCookie(HttpResponseMessage response) =>
        Microsoft.Net.Http.Headers.SetCookieHeaderValue
            .ParseList(response.Headers.GetValues(HeaderNames.SetCookie).ToList())
            .Single(cookie => cookie.Name == HangfireDashboardAuth.CookieName);

    private static string CreateJwt(string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TokenKey));
        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://shop.test", "https://shop.test",
            [new Claim("nameid", "user-1"), new Claim("unique_name", "someone"), new Claim("role", role)],
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha512)));
    }

    // Encrypted with the server's own keys, so only the role and the age decide the outcome.
    private string ForgeCookieFor(string role, DateTimeOffset? issued = null)
    {
        var options = _app.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(HangfireDashboardAuth.Scheme);
        var issuedAt = issued ?? DateTimeOffset.UtcNow;
        var ticket = new AuthenticationTicket(
            new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, role)], HangfireDashboardAuth.Scheme)),
            new AuthenticationProperties { IssuedUtc = issuedAt, ExpiresUtc = issuedAt + options.ExpireTimeSpan },
            HangfireDashboardAuth.Scheme);
        return $"{HangfireDashboardAuth.CookieName}={options.TicketDataFormat.Protect(ticket)}";
    }
}
