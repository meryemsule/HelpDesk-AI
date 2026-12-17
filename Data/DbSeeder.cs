using ChatBotApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChatBotApi.Data;

public static class DbSeeder
{
    public static async Task SeedAdminAsync(AppDbContext db, IConfiguration config)
    {
        var email = config["SeedAdmin:Email"]?.Trim();
        var password = config["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password)) return;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || password.Length < 12)
            throw new InvalidOperationException("SeedAdmin için e-posta ve en az 12 karakterlik parola gerekli.");
        if (await db.Users.AnyAsync(u => u.Email == email)) return;
        var admin = new User { FirstName = "Sistem", LastName = "Yöneticisi", Email = email, RoleId = (int)RoleType.Admin };
        admin.Password = new PasswordHasher<User>().HashPassword(admin, password);
        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}
