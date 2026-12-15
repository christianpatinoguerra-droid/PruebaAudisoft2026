using AcademicManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        if (!await db.Users.AnyAsync())
        {
            var user = new User { Email = "admin@academicmanager.local", Role = "Administrator" };
            user.PasswordHash = services.GetRequiredService<IPasswordHasher<User>>().HashPassword(user, "Admin123!Change");
            db.Users.Add(user);
        }
        if (!await db.Students.AnyAsync())
        {
            db.Students.AddRange(new Student { Name = "Laura Gómez" }, new Student { Name = "Carlos Rodríguez" }, new Student { Name = "Mariana Torres" });
        }
        if (!await db.Teachers.AnyAsync())
        {
            db.Teachers.AddRange(new Teacher { Name = "Andrés Martínez" }, new Teacher { Name = "Diana Herrera" });
        }
        await db.SaveChangesAsync();
    }
}
