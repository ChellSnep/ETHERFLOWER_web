using Microsoft.AspNetCore.Identity;

namespace EtherFlower.Infrastructure.Identity;

/// <summary>Użytkownik sklepu (tabela users). Rozszerza standardowego użytkownika ASP.NET Core Identity.</summary>
public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}
