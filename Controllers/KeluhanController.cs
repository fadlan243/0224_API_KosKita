using System.Security.Claims;
using KosKita.Api.Data;
using KosKita.Api.Dtos;
using KosKita.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Controllers;

[ApiController]
[Route("api/keluhan")]
[Authorize]
public class KeluhanController : ControllerBase
{
    private readonly AppDbContext _db;
    public KeluhanController(AppDbContext db) => _db = db;

    // REQ-KLH-04, KLH-05, KLH-11: Read + Search by judul/status
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] string? status)
    {
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _db.Keluhan
            .Include(k => k.Penghuni)
            .AsQueryable();

        // REQ-KLH-05: Penghuni hanya lihat miliknya
        if (userRole == "Penghuni")
        {
            var penghuni = await _db.Penghuni.FirstOrDefaultAsync(p => p.UserId == userId);
            if (penghuni is null) return Ok(new List<KeluhanResponse>());
            query = query.Where(k => k.PenghuniId == penghuni.Id);
        }

        // REQ-KLH-11: Search by judul atau status
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(k => k.Judul.ToLower().Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim();
            query = query.Where(k => k.Status == st);
        }

        var data = await query
            .OrderByDescending(k => k.CreatedAt)
            .Select(k => new KeluhanResponse(
                k.Id, k.PenghuniId, k.Penghuni.NamaLengkap, k.Judul,
                k.Isi, k.Status, k.Tanggapan, k.CreatedAt))
            .ToListAsync();

        return Ok(data);
    }

    // REQ-KLH-01, KLH-02, KLH-03, KLH-12: Create (Penghuni)
    [HttpPost]
    [Authorize(Roles = "Penghuni")]
    public async Task<IActionResult> Create([FromBody] KeluhanRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Judul) || string.IsNullOrWhiteSpace(req.Isi))
            return BadRequest(new { message = "Judul dan isi keluhan wajib diisi" });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var penghuni = await _db.Penghuni.FirstOrDefaultAsync(p => p.UserId == userId);
        if (penghuni is null) return BadRequest(new { message = "Data penghuni tidak ditemukan" });

        var keluhan = new Keluhan
        {
            PenghuniId = penghuni.Id,
            Judul = req.Judul.Trim(),
            Isi = req.Isi.Trim(),
            Status = "Baru",
            CreatedAt = DateTime.UtcNow
        };
        _db.Keluhan.Add(keluhan);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Keluhan berhasil dikirim", id = keluhan.Id });
    }

    // REQ-KLH-06: Update isi keluhan (Penghuni, hanya saat status Baru)
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Penghuni")]
    public async Task<IActionResult> Update(int id, [FromBody] KeluhanRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Judul) || string.IsNullOrWhiteSpace(req.Isi))
            return BadRequest(new { message = "Judul dan isi keluhan wajib diisi" });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var penghuni = await _db.Penghuni.FirstOrDefaultAsync(p => p.UserId == userId);
        var keluhan = await _db.Keluhan.FindAsync(id);
        if (keluhan is null) return NotFound(new { message = "Keluhan tidak ditemukan" });
        if (penghuni is null || keluhan.PenghuniId != penghuni.Id) return Forbid();

        // REQ-KLH-06: hanya bisa edit saat status Baru
        if (keluhan.Status != "Baru")
            return BadRequest(new { message = "Keluhan hanya bisa diedit saat status Baru" });

        keluhan.Judul = req.Judul.Trim();
        keluhan.Isi = req.Isi.Trim();
        await _db.SaveChangesAsync();
        return Ok(new { message = "Keluhan diperbarui" });
    }

    // REQ-KLH-07, KLH-08: Tanggapi keluhan (Pemilik)
    [HttpPatch("{id:int}/tanggapi")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Tanggapi(int id, [FromBody] TanggapanRequest req)
    {
        var keluhan = await _db.Keluhan.FindAsync(id);
        if (keluhan is null) return NotFound(new { message = "Keluhan tidak ditemukan" });

        if (req.Status != "Diproses" && req.Status != "Selesai")
            return BadRequest(new { message = "Status harus Diproses atau Selesai" });

        keluhan.Tanggapan = string.IsNullOrWhiteSpace(req.Tanggapan) ? keluhan.Tanggapan : req.Tanggapan.Trim();
        keluhan.Status = req.Status;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Tanggapan tersimpan" });
    }

    // REQ-KLH-09, KLH-10: Delete keluhan
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var keluhan = await _db.Keluhan.FindAsync(id);
        if (keluhan is null) return NotFound(new { message = "Keluhan tidak ditemukan" });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role);

        // REQ-KLH-09: Penghuni hanya boleh hapus miliknya sendiri
        if (role == "Penghuni")
        {
            var penghuni = await _db.Penghuni.FirstOrDefaultAsync(p => p.UserId == userId);
            if (penghuni is null || keluhan.PenghuniId != penghuni.Id) return Forbid();
        }

        _db.Keluhan.Remove(keluhan);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}