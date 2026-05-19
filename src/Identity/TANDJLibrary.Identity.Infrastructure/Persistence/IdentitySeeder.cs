using Microsoft.EntityFrameworkCore;
using TANDJLibrary.Identity.Domain.Entities;
using TANDJLibrary.Identity.Domain.Enums;

namespace TANDJLibrary.Identity.Infrastructure.Persistence;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IdentityDbContext context)
    {
        if (await context.Users.AnyAsync()) return;

        var admin = User.Create("admin@tandjlibrary.com", BCrypt.Net.BCrypt.HashPassword("Admin123!"), UserRole.Admin);
        var user = User.Create("user@tandjlibrary.com", BCrypt.Net.BCrypt.HashPassword("User1234!"), UserRole.User);

        context.Users.AddRange(admin, user);
        await context.SaveChangesAsync();
    }
}
