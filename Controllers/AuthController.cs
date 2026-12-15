using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AcademicManager.Contracts;
using AcademicManager.Data;
using AcademicManager.Models;
using AcademicManager.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AppDbContext db, IPasswordHasher<User> hasher, ITokenService tokens) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed) return Unauthorized(new { message = "Credenciales incorrectas." });
        var result = await tokens.CreateAsync(user);
        return Ok(new TokenResponse(result.AccessToken, result.RefreshToken, result.ExpiresAt, user.Email, user.Role));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<TokenResponse>> Refresh(RefreshRequest request)
    {
        var result = await tokens.RefreshAsync(request.RefreshToken);
        if (result is null) return Unauthorized(new { message = "La sesión ha expirado. Inicia sesión nuevamente." });
        return Ok(new TokenResponse(result.Value.AccessToken, result.Value.RefreshToken, result.Value.ExpiresAt, result.Value.User.Email, result.Value.User.Role));
    }


    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var identity = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!int.TryParse(identity, out var userId)) return Unauthorized();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == userId);
        if (user is null) return NotFound();
        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword) == PasswordVerificationResult.Failed) return BadRequest(new { message = "La contraseña actual no es correcta." });
        user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
        foreach (var token in await db.RefreshTokens.Where(x => x.UserId == userId && x.RevokedAtUtc == null).ToListAsync()) token.RevokedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Administrator")]
    [HttpGet("users")]
    public async Task<ActionResult<IReadOnlyList<UserAdminResponse>>> Users()
        => Ok(await db.Users.AsNoTracking().OrderBy(x => x.Email).Select(x => new UserAdminResponse(x.Id, x.Email, x.Role, x.CreatedAtUtc)).ToListAsync());

    [Authorize(Roles = "Administrator")]
    [HttpPost("users")]
    public async Task<ActionResult<UserAdminResponse>> CreateUser(CreateUserRequest request)
    {
        var role = NormalizeRole(request.Role);
        if (role is null) return BadRequest(new { message = "Rol no válido. Usa Administrator, Teacher o Viewer." });
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(x => x.Email == email)) return Conflict(new { message = "Ya existe una cuenta con ese correo." });
        var user = new User { Email = email, Role = role };
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return Created("api/auth/users", new UserAdminResponse(user.Id, user.Email, user.Role, user.CreatedAtUtc));
    }

    [Authorize(Roles = "Administrator")]
    [HttpPut("users/{id:int}/role")]
    public async Task<IActionResult> UpdateRole(int id, UpdateUserRoleRequest request)
    {
        var role = NormalizeRole(request.Role);
        if (role is null) return BadRequest(new { message = "Rol no válido. Usa Administrator, Teacher o Viewer." });
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        if (user.Id == GetCurrentUserId() && role != "Administrator") return BadRequest(new { message = "No puedes quitarte tu propio rol de administrador." });
        user.Role = role;
        foreach (var token in await db.RefreshTokens.Where(x => x.UserId == id && x.RevokedAtUtc == null).ToListAsync()) token.RevokedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Administrator")]
    [HttpDelete("users/{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        if (id == GetCurrentUserId()) return BadRequest(new { message = "No puedes eliminar tu propia cuenta." });
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        db.Users.Remove(user);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private int GetCurrentUserId() => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
    private static string? NormalizeRole(string role) => role.Trim().ToLowerInvariant() switch { "administrator" or "admin" or "administrador" => "Administrator", "teacher" or "profesor" => "Teacher", "viewer" or "consulta" => "Viewer", _ => null };

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest request)
    {
        await tokens.RevokeAsync(request.RefreshToken);
        return NoContent();
    }
}
