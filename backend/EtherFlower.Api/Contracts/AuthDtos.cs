using System.ComponentModel.DataAnnotations;

namespace EtherFlower.Api.Contracts;

public class RegisterRequest
{
    [Required(ErrorMessage = "Podaj adres e-mail."), EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail."), StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj hasło."), StringLength(100, MinimumLength = 8, ErrorMessage = "Hasło musi mieć co najmniej 8 znaków.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj imię lub pseudonim."), StringLength(100)]
    public string DisplayName { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required(ErrorMessage = "Podaj adres e-mail."), EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj hasło.")]
    public string Password { get; set; } = string.Empty;
}

public record UserInfoDto(string Id, string Email, string DisplayName, List<string> Roles);

public record AuthResponse(string AccessToken, DateTimeOffset ExpiresAt, UserInfoDto User);
