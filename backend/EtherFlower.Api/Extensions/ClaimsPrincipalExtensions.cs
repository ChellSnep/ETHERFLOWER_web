using System.Security.Claims;

namespace EtherFlower.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Id zalogowanego użytkownika z tokenu JWT (claim "sub") albo null dla niezalogowanych.</summary>
    public static string? GetUserId(this ClaimsPrincipal user) => user.FindFirst("sub")?.Value;
}
