using System.Text;
using EtherFlower.Infrastructure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace EtherFlower.Api.Auth;

/// <summary>Tworzy podpisane tokeny JWT. Serwer nie trzyma sesji – całą tożsamość niesie token.</summary>
public class TokenService(IOptions<JwtOptions> options)
{
    public (string Token, DateTimeOffset ExpiresAt) CreateToken(AppUser user, IEnumerable<string> roles)
    {
        var jwt = options.Value;
        var expires = DateTime.UtcNow.AddMinutes(jwt.ExpiresMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            Expires = expires,
            Claims = new Dictionary<string, object>
            {
                ["sub"] = user.Id,
                ["email"] = user.Email ?? string.Empty,
                ["name"] = user.DisplayName,
                ["role"] = roles.ToArray()
            },
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)), SecurityAlgorithms.HmacSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), new DateTimeOffset(expires));
    }
}
