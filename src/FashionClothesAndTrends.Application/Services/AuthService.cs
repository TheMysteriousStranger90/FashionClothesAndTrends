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

    public async Task<UserDto> FindByEmailFromClaims(object ob)
    {
        var claimsPrincipal = ob as ClaimsPrincipal;
        var email = claimsPrincipal?.FindFirstValue(ClaimTypes.Email);

        if (email == null)
        {
            throw new ForbiddenException("Invalid claims principal");
        }

        var user = await _unitOfWork.UserManager.Users
            .Include(u => u.UserPhotos)
            .FirstOrDefaultAsync(u => u.Email == email);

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

    public async Task<UserDto> LoginAsync(LoginDto loginDto)
    {
        var user = await _unitOfWork.UserManager.Users
            .Include(u => u.UserPhotos)
            .SingleOrDefaultAsync(x => x.Email == loginDto.Email);

        if (user == null)
            throw new UnauthorizedException("Invalid email");

        var result = await _unitOfWork.SignInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

        if (!result.Succeeded)
            throw new UnauthorizedException("Invalid password");

        var userDto = _mapper.Map<UserDto>(user);
        userDto.Token = await _tokenService.CreateToken(user);

        return userDto;
    }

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

    public async Task<bool> ConfirmEmailAsync(string userName, string token)
    {
        var user = await _unitOfWork.UserManager.FindByNameAsync(userName);
        if (user == null) throw new NotFoundException("User doesn't exist");
        var result = await _unitOfWork.UserManager.ConfirmEmailAsync(user, token);
        return result.Succeeded;
    }

    public async Task<string> GenerateEmailConfirmationTokenAsync(string userName)
    {
        var user = await _unitOfWork.UserManager.FindByNameAsync(userName);
        if (user == null) throw new NotFoundException("User doesn't exist");
        return await _unitOfWork.UserManager.GenerateEmailConfirmationTokenAsync(user);
    }

    public async Task<bool> ResetPasswordAsync(string userName, string token, string newPassword)
    {
        var user = await _unitOfWork.UserManager.FindByNameAsync(userName);
        if (user == null) throw new NotFoundException("User doesn't exist");
        var result = await _unitOfWork.UserManager.ResetPasswordAsync(user, token, newPassword);
        return result.Succeeded;
    }

    public async Task<string> GeneratePasswordResetTokenAsync(string userName)
    {
        var user = await _unitOfWork.UserManager.FindByNameAsync(userName);
        if (user == null) throw new NotFoundException("User doesn't exist");
        return await _unitOfWork.UserManager.GeneratePasswordResetTokenAsync(user);
    }

    public async Task<bool> ChangePasswordAsync(string userName, string currentPassword, string newPassword)
    {
        var user = await _unitOfWork.UserManager.FindByNameAsync(userName);
        if (user == null) throw new NotFoundException("User doesn't exist");
        var result = await _unitOfWork.UserManager.ChangePasswordAsync(user, currentPassword, newPassword);
        return result.Succeeded;
    }
}
