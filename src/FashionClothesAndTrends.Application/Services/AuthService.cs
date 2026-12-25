using System.Security.Claims;
using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly IMapper _mapper;

    public AuthService(IUnitOfWork unitOfWork, IMapper mapper, ITokenService tokenService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tokenService = tokenService;
    }

    public async Task<UserDto> FindByEmailFromClaims(object ob, CancellationToken cancellationToken)
    {
        var claimsPrincipal = ob as ClaimsPrincipal;
        var email = claimsPrincipal?.FindFirstValue(ClaimTypes.Email);

        if (email == null)
        {
            throw new ForbiddenException("Invalid claims principal");
        }

        var user = await _unitOfWork.UserManager.Users
            .Include(u => u.UserPhotos)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("User not found");
        }

        var userDto = _mapper.Map<UserDto>(user);
        userDto.Token = await _tokenService.CreateToken(user);

        return userDto;
    }

    public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
    {
        if (await CheckEmailExistsAsync(registerDto.Email))
            throw new ConflictException("This email is already registered.", "account.email-taken");

        var user = _mapper.Map<User>(registerDto);

        string baseUsername = $"{registerDto.FirstName}{registerDto.LastName}";
        string uniqueUsername;
        do
        {
            uniqueUsername = $"{baseUsername}{Random.Shared.Next(100, 999)}";
        } while (await CheckUserNameExistsAsync(uniqueUsername));

        user.UserName = uniqueUsername.ToLowerInvariant();
        user.Email = registerDto.Email.ToLowerInvariant();
        user.Created = DateTime.UtcNow;
        user.LastActive = DateTime.UtcNow;

        var result = await _unitOfWork.UserManager.CreateAsync(user, registerDto.Password);

        if (!result.Succeeded)
            throw new CustomException("Registration failed.", result.Errors.Select(e => e.Description).ToList(),
                System.Net.HttpStatusCode.BadRequest, "account.registration-failed");

        var roleResult = await _unitOfWork.UserManager.AddToRoleAsync(user, "Buyer");

        if (!roleResult.Succeeded)
            throw new InternalServerException("Failed to assign the default role.");

        var userDto = _mapper.Map<UserDto>(user);
        userDto.Token = await _tokenService.CreateToken(user);

        return userDto;
    }

    public async Task<UserDto> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken)
    {
        // Emails are stored lower-cased but users type them freely; compare the normalized form.
        var normalizedEmail = _unitOfWork.UserManager.NormalizeEmail(loginDto.Email);
        var user = await _unitOfWork.UserManager.Users
            .Include(u => u.UserPhotos)
            .SingleOrDefaultAsync(x => x.NormalizedEmail == normalizedEmail, cancellationToken);

        // One answer for "no such user" and "wrong password", so the endpoint can't be used to find accounts.
        if (user == null)
            throw InvalidCredentials();

        var result = await _unitOfWork.SignInManager.CheckPasswordSignInAsync(user, loginDto.Password,
            lockoutOnFailure: true);

        if (result.IsLockedOut)
            throw new UnauthorizedException("Too many failed sign-in attempts. Try again in a few minutes.",
                "account.locked-out");

        if (!result.Succeeded)
            throw InvalidCredentials();

        var userDto = _mapper.Map<UserDto>(user);
        userDto.Token = await _tokenService.CreateToken(user);

        return userDto;
    }

    private static UnauthorizedException InvalidCredentials() =>
        new("Invalid email or password.", "account.invalid-credentials");

    public async Task<bool> CheckUserNameExistsAsync(string userName)
    {
        if (userName == null) throw new NotFoundException("UserName doesn't exist");
        // FindByNameAsync compares the normalized name, so the check is case-insensitive.
        return await _unitOfWork.UserManager.FindByNameAsync(userName) != null;
    }

    public async Task<bool> CheckEmailExistsAsync(string email)
    {
        if (email == null) throw new NotFoundException("Email doesn't exist");
        return await _unitOfWork.UserManager.FindByEmailAsync(email) != null;
    }

    public async Task<bool> ConfirmEmailAsync(ConfirmEmailDto confirmEmailDto)
    {
        ArgumentNullException.ThrowIfNull(confirmEmailDto);

        // An unknown email answers like a bad token, so the endpoint doesn't reveal accounts.
        var user = await _unitOfWork.UserManager.FindByEmailAsync(confirmEmailDto.Email);
        if (user == null) return false;

        var result = await _unitOfWork.UserManager.ConfirmEmailAsync(user, confirmEmailDto.Token);
        return result.Succeeded;
    }

    public async Task<string> GenerateEmailConfirmationTokenAsync(string userName)
    {
        var user = await _unitOfWork.UserManager.FindByNameAsync(userName);
        if (user == null) throw new NotFoundException("User doesn't exist");
        return await _unitOfWork.UserManager.GenerateEmailConfirmationTokenAsync(user);
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
    {
        ArgumentNullException.ThrowIfNull(resetPasswordDto);

        var user = await _unitOfWork.UserManager.FindByEmailAsync(resetPasswordDto.Email);
        if (user == null) return false;

        var result = await _unitOfWork.UserManager.ResetPasswordAsync(user, resetPasswordDto.Token,
            resetPasswordDto.NewPassword);
        return result.Succeeded;
    }

    public async Task<string> GeneratePasswordResetTokenAsync(string userName)
    {
        var user = await _unitOfWork.UserManager.FindByNameAsync(userName);
        if (user == null) throw new NotFoundException("User doesn't exist");
        return await _unitOfWork.UserManager.GeneratePasswordResetTokenAsync(user);
    }

    public async Task ChangePasswordAsync(string userId, ChangePasswordDto changePasswordDto)
    {
        ArgumentNullException.ThrowIfNull(changePasswordDto);

        var user = await _unitOfWork.UserManager.FindByIdAsync(userId)
                   ?? throw new NotFoundException("User not found.");

        var result = await _unitOfWork.UserManager.ChangePasswordAsync(user, changePasswordDto.CurrentPassword,
            changePasswordDto.NewPassword);

        if (!result.Succeeded)
        {
            throw new CustomException("The password could not be changed.",
                result.Errors.Select(e => e.Description).ToList(), System.Net.HttpStatusCode.BadRequest,
                "account.password-change-failed");
        }
    }
}
