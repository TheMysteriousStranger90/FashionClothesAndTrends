using System.Security.Claims;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace FashionClothesAndTrends.WebAPI.Tests;

public class AccountControllerTests
{
    private readonly Mock<IAuthService> _authServiceMock = new();
    private readonly AccountController _accountController;

    public AccountControllerTests()
    {
        _accountController = new AccountController(_authServiceMock.Object, NullLogger<AccountController>.Instance);
    }

    private static RegisterDto CreateRegisterDto() => new()
    {
        FirstName = "Dima",
        LastName = "Pupkin",
        Gender = "male",
        DateOfBirth = new DateOnly(1991, 2, 2),
        Email = "user93@example.com",
        Password = "Pa$$w0rd"
    };

    private static UserDto CreateUserDto() => new()
    {
        Id = Guid.NewGuid(),
        Username = "dima93",
        Email = "user93@example.com",
        Token = "some-token"
    };

    [Fact]
    public async Task Register_WhenRegistrationSucceeds_ReturnsOkWithUser()
    {
        var registerDto = CreateRegisterDto();
        var userDto = CreateUserDto();
        _authServiceMock.Setup(s => s.RegisterAsync(registerDto)).ReturnsAsync(userDto);

        var result = await _accountController.Register(registerDto);

        result.Result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(userDto);
    }

    [Fact]
    public async Task Register_WhenEmailIsTaken_PropagatesConflictForTheExceptionHandler()
    {
        var registerDto = CreateRegisterDto();
        _authServiceMock.Setup(s => s.RegisterAsync(registerDto))
            .ThrowsAsync(new ConflictException("This email is already registered.", "account.email-taken"));

        var act = () => _accountController.Register(registerDto);

        (await act.Should().ThrowAsync<ConflictException>()).Which.ErrorCode.Should().Be("account.email-taken");
    }

    [Fact]
    public async Task Login_WhenCredentialsAreValid_ReturnsOkWithUser()
    {
        var loginDto = new LoginDto { Email = "user93@example.com", Password = "Pa$$w0rd" };
        var userDto = CreateUserDto();
        _authServiceMock.Setup(s => s.LoginAsync(loginDto, It.IsAny<CancellationToken>())).ReturnsAsync(userDto);

        var result = await _accountController.Login(loginDto, CancellationToken.None);

        result.Result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(userDto);
    }

    [Fact]
    public async Task Login_WhenCredentialsAreInvalid_PropagatesUnauthorized()
    {
        var loginDto = new LoginDto { Email = "user93@example.com", Password = "wrong" };
        _authServiceMock.Setup(s => s.LoginAsync(loginDto, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedException("Invalid email or password."));

        var act = () => _accountController.Login(loginDto, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task ConfirmEmail_WhenTokenIsValid_ReturnsNoContent()
    {
        var dto = new ConfirmEmailDto("user93@example.com", "token");
        _authServiceMock.Setup(s => s.ConfirmEmailAsync(dto)).ReturnsAsync(true);

        var result = await _accountController.ConfirmEmail(dto);

        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task ConfirmEmail_WhenTokenIsInvalid_ThrowsInvalidToken()
    {
        var dto = new ConfirmEmailDto("user93@example.com", "bad");
        _authServiceMock.Setup(s => s.ConfirmEmailAsync(dto)).ReturnsAsync(false);

        var act = () => _accountController.ConfirmEmail(dto);

        (await act.Should().ThrowAsync<BadRequestException>()).Which.ErrorCode.Should().Be("account.invalid-token");
    }

    [Fact]
    public async Task ResetPassword_WhenTokenIsValid_ReturnsNoContent()
    {
        var dto = new ResetPasswordDto("user93@example.com", "token", "NewPa$$w0rd");
        _authServiceMock.Setup(s => s.ResetPasswordAsync(dto)).ReturnsAsync(true);

        var result = await _accountController.ResetPassword(dto);

        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task ResetPassword_WhenEmailIsUnknown_AnswersLikeAnInvalidToken()
    {
        var dto = new ResetPasswordDto("ghost@example.com", "token", "NewPa$$w0rd");
        _authServiceMock.Setup(s => s.ResetPasswordAsync(dto)).ReturnsAsync(false);

        var act = () => _accountController.ResetPassword(dto);

        (await act.Should().ThrowAsync<BadRequestException>()).Which.ErrorCode.Should().Be("account.invalid-token");
    }

    [Fact]
    public async Task ChangePassword_UsesTheCallerFromTheToken()
    {
        var dto = new ChangePasswordDto("Pa$$w0rd", "NewPa$$w0rd");
        _accountController.WithUser("user-42");

        var result = await _accountController.ChangePassword(dto);

        result.Should().BeOfType<NoContentResult>();
        _authServiceMock.Verify(s => s.ChangePasswordAsync("user-42", dto), Times.Once);
    }

    [Fact]
    public async Task CheckEmailExistsAsync_WhenEmailExists_ReturnsOkTrue()
    {
        _authServiceMock.Setup(s => s.CheckEmailExistsAsync("user93@example.com")).ReturnsAsync(true);

        var result = await _accountController.CheckEmailExistsAsync("user93@example.com");

        result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().Be(true);
    }

    [Fact]
    public async Task CheckUserNameExistsAsync_WhenUserNameExists_ReturnsOkTrue()
    {
        _authServiceMock.Setup(s => s.CheckUserNameExistsAsync("dima93")).ReturnsAsync(true);

        var result = await _accountController.CheckUserNameExistsAsync("dima93");

        result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().Be(true);
    }

    [Fact]
    public async Task GetCurrentUser_WhenUserIsFound_ReturnsOkWithUser()
    {
        var userDto = CreateUserDto();
        _authServiceMock.Setup(s => s.FindByEmailFromClaims(It.IsAny<ClaimsPrincipal>(),
            It.IsAny<CancellationToken>())).ReturnsAsync(userDto);

        var result = await _accountController.GetCurrentUser(CancellationToken.None);

        result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeEquivalentTo(userDto);
    }

    [Fact]
    public async Task GetCurrentUser_WhenUserIsMissing_PropagatesNotFound()
    {
        _authServiceMock.Setup(s => s.FindByEmailFromClaims(It.IsAny<ClaimsPrincipal>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new NotFoundException("User not found"));

        var act = () => _accountController.GetCurrentUser(CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
