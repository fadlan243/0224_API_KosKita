using KosKita.Api.Models;
using KosKita.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Data;

public static class DbSeeder
{
    public static async Task SeedOwnerAsync(AppDbContext db, IConfiguration cfg)
    {
        if (!await db.Database.CanConnectAsync()) return;

        var email = cfg["SeedOwner:Email"];
        var password = cfg["SeedOwner:Password"];
        var nama = cfg["SeedOwner:Nama"] ?? "Pemilik";
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        if (await db.Users.AnyAsync(u => u.Email == email)) return;

        db.Users.Add(new User
        {
            Nama = nama,
            Email = email,
            PasswordHash = PasswordHasher.Hash(password),
            Role = "Pemilik",
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        Console.WriteLine($"[Seeder] Akun Pemilik dibuat: {email}");
    }
}