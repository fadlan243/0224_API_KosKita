using KosKita.Api.Data;
using KosKita.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    // ============================================================
    // GET /api/users?role=Penghuni&belumMenempati=true
    // REQ-PGH-02: Pemilik memilih akun User role Penghuni yang belum menempati kamar
    // ============================================================
    [HttpGet]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> List(
        [FromQuery] string? role,
        [FromQuery] bool? belumMenempati)
    {
        var query = _db.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(role))
        {
            var r = role.Trim();
            query = query.Where(u => u.Role == r);
        }

        var data = await query
            .OrderBy(u => u.Nama)
            .Select(u => new UserResponse(
                u.Id,
                u.Nama,
                u.Email,
                u.Role,
                _db.Penghuni.Any(p => p.UserId == u.Id && p.Status == "Aktif")
            ))
            .ToListAsync();

        if (belumMenempati == true)
        {
            data = data.Where(u => !u.SudahMenempatiKamar).ToList();
        }

        return Ok(data);
    }
}