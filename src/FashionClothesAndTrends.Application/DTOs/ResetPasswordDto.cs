using System.ComponentModel.DataAnnotations;

namespace FashionClothesAndTrends.Application.DTOs;

public sealed record ResetPasswordDto(
    [Required, EmailAddress] string Email,
    [Required] string Token,
    [Required, StringLength(30, MinimumLength = 6)] string NewPassword);
