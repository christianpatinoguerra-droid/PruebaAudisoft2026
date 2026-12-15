using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AcademicManager.Infrastructure;

public static class UserExtensions
{
    public static int? GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return int.TryParse(value, out var id) ? id : null;
    }
}
