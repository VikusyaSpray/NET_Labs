using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos;

public record RegisterDto(
    [Required, EmailAddress, StringLength(100)] string Email,
    [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль має містити щонайменше 8 символів")] string Password,
    [Required, StringLength(100, MinimumLength = 2)] string FullName,
    [Required, RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Телефон має бути у форматі +380XXXXXXXXX")] string Phone,
    [Required, StringLength(200, MinimumLength = 5)] string DeliveryAddress);

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record TokenDto(string AccessToken, DateTime ExpiresAt);

public record MeDto(
    int UserId,
    string Email,
    string Role,
    int? CustomerId,
    string? FullName,
    string? Phone,
    string? DeliveryAddress);
