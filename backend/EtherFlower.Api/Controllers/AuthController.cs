using EtherFlower.Api.Auth;
using EtherFlower.Api.Contracts;
using EtherFlower.Api.Extensions;
using EtherFlower.Core;
using EtherFlower.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(UserManager<AppUser> users, TokenService tokens) : ControllerBase
{
    // Komunikaty Identity są po angielsku – mapujemy najczęstsze kody błędów na polskie.
    private static readonly Dictionary<string, (string Field, string Message)> IdentityErrors = new()
    {
        ["PasswordTooShort"] = ("Password", "Hasło musi mieć co najmniej 8 znaków."),
        ["PasswordRequiresDigit"] = ("Password", "Hasło musi zawierać cyfrę."),
        ["PasswordRequiresLower"] = ("Password", "Hasło musi zawierać małą literę."),
        ["PasswordRequiresUpper"] = ("Password", "Hasło musi zawierać wielką literę."),
        ["DuplicateEmail"] = ("Email", "Konto z tym adresem e-mail już istnieje."),
        ["DuplicateUserName"] = ("Email", "Konto z tym adresem e-mail już istnieje."),
        ["InvalidEmail"] = ("Email", "Podaj poprawny adres e-mail."),
        ["InvalidUserName"] = ("Email", "Podaj poprawny adres e-mail.")
    };

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var email = request.Email.Trim();
        var user = new AppUser
        {
            UserName = email,
            Email = email,
            DisplayName = request.DisplayName.Trim(),
            EmailConfirmed = true // w projekcie nie wysyłamy e-maili weryfikacyjnych
        };

        var result = await users.CreateAsync(user, request.Password); // hasło trafia do bazy tylko jako hash
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                var (field, message) = IdentityErrors.TryGetValue(error.Code, out var known)
                    ? known
                    : ("Password", error.Description);
                ModelState.AddModelError(field, message);
            }
            return ValidationProblem(ModelState);
        }

        await users.AddToRoleAsync(user, Roles.Customer);
        return await BuildResponseAsync(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        const string invalid = "Nieprawidłowy adres e-mail lub hasło.";

        var user = await users.FindByEmailAsync(request.Email.Trim());
        if (user is null)
            return Problem(title: invalid, statusCode: StatusCodes.Status401Unauthorized);

        if (await users.IsLockedOutAsync(user))
            return Problem(
                title: "Konto jest chwilowo zablokowane po wielu nieudanych próbach logowania. Spróbuj ponownie za kilka minut.",
                statusCode: StatusCodes.Status423Locked);

        if (!await users.CheckPasswordAsync(user, request.Password))
        {
            await users.AccessFailedAsync(user); // po 5 błędach Identity blokuje konto na 5 minut
            return Problem(title: invalid, statusCode: StatusCodes.Status401Unauthorized);
        }

        await users.ResetAccessFailedCountAsync(user);
        return await BuildResponseAsync(user);
    }

    /// <summary>Dane zalogowanego użytkownika (wymaga tokenu).</summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserInfoDto>> Me()
    {
        var user = await users.FindByIdAsync(User.GetUserId() ?? string.Empty);
        if (user is null)
            return Unauthorized();

        return new UserInfoDto(user.Id, user.Email ?? string.Empty, user.DisplayName,
            (await users.GetRolesAsync(user)).ToList());
    }

    private async Task<AuthResponse> BuildResponseAsync(AppUser user)
    {
        var roles = await users.GetRolesAsync(user);
        var (token, expiresAt) = tokens.CreateToken(user, roles);
        return new AuthResponse(token, expiresAt,
            new UserInfoDto(user.Id, user.Email ?? string.Empty, user.DisplayName, roles.ToList()));
    }
}
