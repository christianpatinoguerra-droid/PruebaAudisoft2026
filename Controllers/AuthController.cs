using AcademicManager.Contracts;
using AcademicManager.Data;
using AcademicManager.Infrastructure;
using AcademicManager.Models;
using AcademicManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Controllers;

[Route("api/auth")]
public sealed class AuthController(AppDbContext db, IPasswordHasher<User> hasher, ITokenService tokens) : ApiControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Credenciales incorrectas." });

        var result = await tokens.CreateAsync(user);
        return Ok(new TokenResponse(result.AccessToken, result.RefreshToken, result.ExpiresAt, user.Email, user.Role));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<TokenResponse>> Refresh(RefreshRequest request)
    {
        var result = await tokens.RefreshAsync(request.RefreshToken);
        if (result is null) return Unauthorized(new { message = "La sesión ha expirado. Inicia sesión nuevamente." });

        var (user, accessToken, refreshToken, expiresAt) = result.Value;
        return Ok(new TokenResponse(accessToken, refreshToken, expiresAt, user.Email, user.Role));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest request)
    {
        await tokens.RevokeAsync(request.RefreshToken);
        return NoContent();
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        if (User.GetUserId() is not { } userId) return Unauthorized();

        var user = await db.Users.FindAsync(userId);
        if (user is null) return NotFound();

        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword) == PasswordVerificationResult.Failed)
            return BadRequest(new { message = "La contraseña actual no es correcta." });

        user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
        await db.SaveChangesAsync();
        await tokens.RevokeAllAsync(userId);
        return NoContent();
    }
}
