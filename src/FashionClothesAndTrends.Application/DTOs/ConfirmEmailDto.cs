using System.ComponentModel.DataAnnotations;

namespace FashionClothesAndTrends.Application.DTOs;

public sealed record ConfirmEmailDto(
    [Required, EmailAddress] string Email,
    [Required] string Token);
