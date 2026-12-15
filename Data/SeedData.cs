using AcademicManager.Contracts;
using AcademicManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AcademicManager.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var configuration = services.GetRequiredService<IConfiguration>();

        if (!await db.Users.AnyAsync())
        {
            var admin = new User
            {
                Email = (configuration["Seed:AdminEmail"] ?? "admin@academicmanager.local").Trim().ToLowerInvariant(),
                Role = Roles.Administrator
            };
            var password = configuration["Seed:AdminPassword"] ?? "Admin123!Change";
            admin.PasswordHash = services.GetRequiredService<IPasswordHasher<User>>().HashPassword(admin, password);
            db.Users.Add(admin);
        }

        if (!await db.Students.AnyAsync())
        {
            db.Students.AddRange(
                new Student { Name = "Laura Gómez" },
                new Student { Name = "Carlos Rodríguez" },
                new Student { Name = "Mariana Torres" });
        }

        if (!await db.Teachers.AnyAsync())
        {
            db.Teachers.AddRange(
                new Teacher { Name = "Andrés Martínez" },
                new Teacher { Name = "Diana Herrera" });
        }

        await db.SaveChangesAsync();

        if (!await db.Grades.AnyAsync())
        {
            var students = await db.Students.OrderBy(x => x.Id).Take(3).ToListAsync();
            var teachers = await db.Teachers.OrderBy(x => x.Id).Take(2).ToListAsync();
            if (students.Count == 3 && teachers.Count == 2)
            {
                db.Grades.AddRange(
                    new Grade { Name = "Matemáticas", Student = students[0], Teacher = teachers[0], Value = 4.5m },
                    new Grade { Name = "Historia", Student = students[0], Teacher = teachers[1], Value = 3.8m },
                    new Grade { Name = "Matemáticas", Student = students[1], Teacher = teachers[0], Value = 2.7m },
                    new Grade { Name = "Biología", Student = students[2], Teacher = teachers[1], Value = 4.9m });
                await db.SaveChangesAsync();
            }
        }
    }
}
