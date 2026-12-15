using System.Security.Claims;
using KosKita.Api.Data;
using KosKita.Api.Dtos;
using KosKita.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Controllers;

[ApiController]
[Route("api/pengumuman")]
[Authorize]
public class PengumumanController : ControllerBase
{
    private readonly AppDbContext _db;
    public PengumumanController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search)
    {
        var query = _db.Pengumuman.Include(p => p.User).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(p =>
                p.Judul.ToLower().Contains(s) ||
                p.Isi.ToLower().Contains(s));
        }
        var data = await query
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PengumumanResponse(
                p.Id, p.Judul, p.Isi, p.CreatedAt, p.CreatedBy, p.User.Nama))
            .ToListAsync();
        return Ok(data);
    }

    [HttpPost]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Create([FromBody] PengumumanRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Judul) || string.IsNullOrWhiteSpace(req.Isi))
            return BadRequest(new { message = "Judul dan isi wajib diisi" });
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var p = new Pengumuman
        {
            Judul = req.Judul.Trim(),
            Isi = req.Isi.Trim(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };
        _db.Pengumuman.Add(p);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Pengumuman berhasil dibuat", id = p.Id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Update(int id, [FromBody] PengumumanRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Judul) || string.IsNullOrWhiteSpace(req.Isi))
            return BadRequest(new { message = "Judul dan isi wajib diisi" });
        var p = await _db.Pengumuman.FindAsync(id);
        if (p is null) return NotFound(new { message = "Pengumuman tidak ditemukan" });
        p.Judul = req.Judul.Trim();
        p.Isi = req.Isi.Trim();
        await _db.SaveChangesAsync();
        return Ok(new { message = "Pengumuman diperbarui" });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Pengumuman.FindAsync(id);
        if (p is null) return NotFound(new { message = "Pengumuman tidak ditemukan" });
        _db.Pengumuman.Remove(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}