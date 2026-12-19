using ChatBotApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChatBotApi.Data;

public static class DbSeeder
{
    public static async Task SetupDemoAsync(AppDbContext db)
    {
        const string email = "admin@example.test";
        if (!await db.Users.AnyAsync(u => u.Email == email))
        {
            static string ReadPassword(string label)
            {
                Console.Write(label);
                var value = new System.Text.StringBuilder();
                while (true)
                {
                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return value.ToString(); }
                    if (key.Key == ConsoleKey.Backspace && value.Length > 0)
                    {
                        value.Length--;
                        Console.Write("\b \b");
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        value.Append(key.KeyChar);
                        Console.Write('*');
                    }
                }
            }
            while (true)
            {
                var password = ReadPassword("1/2 Yeni sifre (en az 12 karakter) yazip Enter'a bas: ");
                if (string.IsNullOrWhiteSpace(password) || password.Length < 12)
                {
                    Console.WriteLine("En az 12 karakter gerekli. Tekrar dene.");
                    continue;
                }
                if (password != ReadPassword("2/2 Ayni sifreyi tekrar yazip Enter'a bas: ")) { Console.WriteLine("Sifreler farkli. Bastan dene."); continue; }
                var setup = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> {
                    ["SeedAdmin:Email"] = email, ["SeedAdmin:Password"] = password
                }).Build();
                await SeedAdminAsync(db, setup);
                break;
            }
        }
        Console.WriteLine($"Yonetici girisi: {email}    http://localhost:5092/login");
    }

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
