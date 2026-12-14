using System.ComponentModel.DataAnnotations;

namespace FashionClothesAndTrends.Application.DTOs;

public sealed record ChangePasswordDto(
    [Required] string CurrentPassword,
    [Required, StringLength(30, MinimumLength = 6)] string NewPassword);
