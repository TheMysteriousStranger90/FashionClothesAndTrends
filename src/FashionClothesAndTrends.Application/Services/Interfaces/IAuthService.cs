using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IAuthService
{
    Task<UserDto> FindByEmailFromClaims(object ob, CancellationToken cancellationToken);
    Task<UserDto> RegisterAsync(RegisterDto registerDto);
    Task<UserDto> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken);
    Task<bool> CheckUserNameExistsAsync(string userName);
    Task<bool> CheckEmailExistsAsync(string email);
    Task<bool> ConfirmEmailAsync(ConfirmEmailDto confirmEmailDto);
    Task<string> GenerateEmailConfirmationTokenAsync(string userName);
    Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    Task<string> GeneratePasswordResetTokenAsync(string userName);
    Task ChangePasswordAsync(string userId, ChangePasswordDto changePasswordDto);
}
