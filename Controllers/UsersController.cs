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

[Authorize(Roles = Roles.Administrator), Route("api/users")]
public sealed class UsersController(AppDbContext db, IPasswordHasher<User> hasher, ITokenService tokens) : ApiControllerBase
{
    private const string InvalidRoleMessage = "Rol no válido. Usa Administrator, Teacher o Viewer.";

    [HttpGet]
    public async Task<IReadOnlyList<UserAdminResponse>> Get() =>
        await db.Users.AsNoTracking()
            .OrderBy(x => x.Email)
            .Select(x => new UserAdminResponse(x.Id, x.Email, x.Role, x.CreatedAtUtc))
            .ToListAsync();

    [HttpPost]
    public async Task<ActionResult<UserAdminResponse>> Create(CreateUserRequest request)
    {
        var role = Roles.Normalize(request.Role);
        if (role is null) return BadRequest(new { message = InvalidRoleMessage });

        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(x => x.Email == email))
            return Conflict(new { message = "Ya existe una cuenta con ese correo." });

        var user = new User { Email = email, Role = role };
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();

        return Created($"api/users/{user.Id}", new UserAdminResponse(user.Id, user.Email, user.Role, user.CreatedAtUtc));
    }

    [HttpPut("{id:int}/role")]
    public async Task<IActionResult> UpdateRole(int id, UpdateUserRoleRequest request)
    {
        var role = Roles.Normalize(request.Role);
        if (role is null) return BadRequest(new { message = InvalidRoleMessage });

        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        if (user.Id == User.GetUserId() && role != Roles.Administrator)
            return BadRequest(new { message = "No puedes quitarte tu propio rol de administrador." });

        user.Role = role;
        await db.SaveChangesAsync();
        await tokens.RevokeAllAsync(id);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id == User.GetUserId()) return BadRequest(new { message = "No puedes eliminar tu propia cuenta." });

        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();

        db.Users.Remove(user);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
