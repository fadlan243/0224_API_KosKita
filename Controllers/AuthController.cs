using System.Security.Claims;
using KosKita.Api.Data;
using KosKita.Api.Dtos;
using KosKita.Api.Models;
using KosKita.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;
    private readonly IConfiguration _cfg;

    public AuthController(AppDbContext db, JwtService jwt, IConfiguration cfg)
    {
        _db = db; _jwt = jwt; _cfg = cfg;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { message = "Email dan password wajib diisi" });

        if (req.Password.Length < 8)
            return BadRequest(new { message = "Password minimal 8 karakter" });

        var email = req.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict(new { message = "Email sudah terdaftar" });

        // REQ-AUTH-01: Registrasi mandiri untuk Penghuni
        var role = req.Role ?? "Penghuni";
        if (role != "Penghuni")
            return BadRequest(new { message = "Registrasi mandiri hanya untuk Penghuni" });

        var user = new User
        {
            Nama = req.Nama.Trim(),
            Email = email,
            PasswordHash = PasswordHasher.Hash(req.Password),
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(await BuildAuthResponse(user));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) ||
            string.IsNullOrWhiteSpace(req.Password))
        {
            return BadRequest(new
            {
                message = "Email dan password wajib diisi"
            });
        }

        var email = req.Email.Trim().ToLowerInvariant();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null ||
            !PasswordHasher.Verify(req.Password, user.PasswordHash))
        {
            return Unauthorized(new
            {
                message = "Email atau password salah"
            });
        }

        return Ok(await BuildAuthResponse(user));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest req)
    {
        var token = await _db.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == req.RefreshToken);

        if (token is null || token.IsRevoked || token.ExpiredAt < DateTime.UtcNow)
            return Unauthorized(new { message = "Refresh token tidak valid / kedaluwarsa" });

        token.IsRevoked = true;
        return Ok(await BuildAuthResponse(token.User));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var tokens = await _db.RefreshTokens.Where(t => t.UserId == userId && !t.IsRevoked).ToListAsync();
        foreach (var t in tokens) t.IsRevoked = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<AuthResponse> BuildAuthResponse(User user)
    {
        var access = _jwt.GenerateAccessToken(user);
        var refresh = _jwt.GenerateRefreshToken();
        var days = int.Parse(_cfg["Jwt:RefreshDays"] ?? "14");

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            Token = refresh,
            ExpiredAt = DateTime.UtcNow.AddDays(days)
        });
        await _db.SaveChangesAsync();

        var minutes = int.Parse(_cfg["Jwt:AccessMinutes"] ?? "60");
        return new AuthResponse(access, refresh, minutes * 60, user.Role, user.Id, user.Nama);
    }
}