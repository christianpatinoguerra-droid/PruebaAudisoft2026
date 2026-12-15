using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AcademicManager.Data;
using AcademicManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AcademicManager.Services;

public interface ITokenService
{
    Task<(string AccessToken, string RefreshToken, DateTime ExpiresAt)> CreateAsync(User user);
    Task<(User User, string AccessToken, string RefreshToken, DateTime ExpiresAt)?> RefreshAsync(string refreshToken);
    Task RevokeAsync(string refreshToken);
    Task RevokeAllAsync(int userId);
}

public sealed class TokenService(AppDbContext db, IConfiguration configuration) : ITokenService
{
    public async Task<(string AccessToken, string RefreshToken, DateTime ExpiresAt)> CreateAsync(User user)
    {
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(configuration.GetValue("Jwt:AccessTokenMinutes", 15));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!));
        var jwt = new JwtSecurityToken(
            configuration["Jwt:Issuer"],
            configuration["Jwt:Audience"],
            claims,
            now,
            expires,
            new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        db.RefreshTokens.Add(new RefreshToken
        {
            TokenHash = Hash(refreshToken),
            UserId = user.Id,
            ExpiresAtUtc = now.AddDays(configuration.GetValue("Jwt:RefreshTokenDays", 7))
        });
        await db.SaveChangesAsync();

        return (new JwtSecurityTokenHandler().WriteToken(jwt), refreshToken, expires);
    }

    public async Task<(User User, string AccessToken, string RefreshToken, DateTime ExpiresAt)?> RefreshAsync(string refreshToken)
    {
        var hash = Hash(refreshToken);
        var stored = await db.RefreshTokens.Include(x => x.User).SingleOrDefaultAsync(x => x.TokenHash == hash);
        if (stored is null || stored.RevokedAtUtc is not null || stored.ExpiresAtUtc <= DateTime.UtcNow) return null;

        // El token usado se revoca y el nuevo se guarda en el mismo SaveChanges de CreateAsync.
        stored.RevokedAtUtc = DateTime.UtcNow;
        var issued = await CreateAsync(stored.User);
        return (stored.User, issued.AccessToken, issued.RefreshToken, issued.ExpiresAt);
    }

    public async Task RevokeAsync(string refreshToken)
    {
        var hash = Hash(refreshToken);
        await db.RefreshTokens
            .Where(x => x.TokenHash == hash && x.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAtUtc, DateTime.UtcNow));
    }

    public Task RevokeAllAsync(int userId) =>
        db.RefreshTokens
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAtUtc, DateTime.UtcNow));

    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
