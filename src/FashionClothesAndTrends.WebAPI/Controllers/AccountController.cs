using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Extensions;
using FashionClothesAndTrends.WebAPI.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FashionClothesAndTrends.WebAPI.Controllers;

public class AccountController : BaseApiController
{
    private readonly IAuthService _authService;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        IAuthService authService,
        ILogger<AccountController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Registers a new user
    /// </summary>
    /// <response code="200">Returns the newly created user</response>
    /// <response code="400">If the registration data is invalid</response>
    /// <response code="409">If the email is already registered</response>
    /// <response code="429">Too many requests</response>
    [AllowAnonymous]
    [HttpPost("register")]
    [EnableRateLimiting("registration")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterDto registerDto)
    {
        var user = await _authService.RegisterAsync(registerDto);
        _logger.UserRegistered(user.Id);

        return Ok(user);
    }

    /// <summary>
    /// Authenticates a user
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [EnableRateLimiting("authentication")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto, CancellationToken cancellationToken)
    {
        var user = await _authService.LoginAsync(loginDto, cancellationToken);
        _logger.UserLoggedIn(user.Id);

        return Ok(user);
    }

    [AllowAnonymous]
    [HttpPost("confirm-email")]
    [EnableRateLimiting("authentication")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ConfirmEmail(ConfirmEmailDto confirmEmailDto)
    {
        return await _authService.ConfirmEmailAsync(confirmEmailDto)
            ? NoContent()
            : throw InvalidToken();
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    [EnableRateLimiting("authentication")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
    {
        return await _authService.ResetPasswordAsync(resetPasswordDto)
            ? NoContent()
            : throw InvalidToken();
    }

    // The account comes from the access token, never from the request, so a caller can only
    // change their own password, and only by proving they know the current one.
    [Authorize]
    [HttpPost("change-password")]
    [EnableRateLimiting("authentication")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
    {
        await _authService.ChangePasswordAsync(User.GetUserId(), changePasswordDto);
        return NoContent();
    }

    // Used by the sign-up form for inline validation.
    [AllowAnonymous]
    [HttpGet("check-email-exists")]
    public async Task<ActionResult<bool>> CheckEmailExistsAsync([FromQuery] string email)
    {
        return Ok(await _authService.CheckEmailExistsAsync(email));
    }

    [AllowAnonymous]
    [HttpGet("check-username-exists")]
    public async Task<ActionResult<bool>> CheckUserNameExistsAsync([FromQuery] string userName)
    {
        return Ok(await _authService.CheckUserNameExistsAsync(userName));
    }

    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    // The response carries a fresh access token, so nothing may cache it.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<ActionResult<UserDto>> GetCurrentUser(CancellationToken cancellationToken)
    {
        return Ok(await _authService.FindByEmailFromClaims(User, cancellationToken));
    }

    private static BadRequestException InvalidToken() =>
        new("The link is invalid or has expired.", "account.invalid-token");
}
