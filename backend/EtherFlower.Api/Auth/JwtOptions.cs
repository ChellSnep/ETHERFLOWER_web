namespace EtherFlower.Api.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>Klucz do podpisywania tokenów (min. 32 znaki). Ustawiany przez zmienną środowiskową Jwt__Key.</summary>
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "EtherFlower";
    public string Audience { get; set; } = "EtherFlowerWeb";
    public int ExpiresMinutes { get; set; } = 120;
}
