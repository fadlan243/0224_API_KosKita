
using System.Security.Claims;
using KosKita.Api.Data;
using KosKita.Api.Dtos;
using KosKita.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Controllers;

[ApiController]
[Route("api/kamar")]
[Authorize]
public class KamarController : ControllerBase
{
    private readonly AppDbContext _db;

    public KamarController(AppDbContext db) => _db = db;

    // ============================================================
    // GET /api/kamar?search=xxx
    // Semua role bisa melihat daftar kamar
    // ============================================================
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? search,
        [FromQuery] string? status)
    {
        var query = _db.Kamar.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();

            query = query.Where(k =>
                k.NomorKamar.ToLower().Contains(s) ||
                k.Tipe.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim();
            query = query.Where(k => k.Status == st);
        }

        var data = await query
            .OrderBy(k => k.NomorKamar)
            .Select(k => new KamarResponse(
                k.Id,
                k.NomorKamar,
                k.Tipe,
                k.HargaPerBulan,
                k.Fasilitas,
                k.Status,
                k.FotoPath))
            .ToListAsync();

        return Ok(data);
    }

    // ============================================================
    // GET /api/kamar/{id}
    // ============================================================
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var k = await _db.Kamar.FindAsync(id);

        if (k is null)
            return NotFound(new { message = "Kamar tidak ditemukan" });

        return Ok(new KamarResponse(
            k.Id,
            k.NomorKamar,
            k.Tipe,
            k.HargaPerBulan,
            k.Fasilitas,
            k.Status,
            k.FotoPath));
    }

    // ============================================================
    // POST /api/kamar (khusus Pemilik)
    // ============================================================
    [HttpPost]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Create([FromBody] KamarRequest req)
    {
        var err = Validate(req);

        if (err != null)
            return BadRequest(new { message = err });

        // Normalisasi nomor kamar menjadi huruf kapital
        var nomorKamar = req.NomorKamar.Trim().ToUpperInvariant();

        // Pengecekan nomor kamar tanpa membedakan huruf besar/kecil
        var exists = await _db.Kamar.AnyAsync(k =>
            k.NomorKamar.ToUpper() == nomorKamar);

        if (exists)
            return Conflict(new { message = "Nomor kamar sudah dipakai" });

        var kamar = new Kamar
        {
            NomorKamar = nomorKamar,
            Tipe = req.Tipe.Trim(),
            HargaPerBulan = req.HargaPerBulan,
            Fasilitas = req.Fasilitas?.Trim(),
            Status = req.Status ?? "Kosong",
            FotoPath = req.FotoPath
        };

        _db.Kamar.Add(kamar);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = kamar.Id },
            new KamarResponse(
                kamar.Id,
                kamar.NomorKamar,
                kamar.Tipe,
                kamar.HargaPerBulan,
                kamar.Fasilitas,
                kamar.Status,
                kamar.FotoPath));
    }

    // ============================================================
    // PUT /api/kamar/{id} (khusus Pemilik)
    // ============================================================
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] KamarRequest req)
    {
        var kamar = await _db.Kamar.FindAsync(id);

        if (kamar is null)
            return NotFound(new { message = "Kamar tidak ditemukan" });

        var err = Validate(req);

        if (err != null)
            return BadRequest(new { message = err });

        // Normalisasi nomor kamar menjadi huruf kapital
        var nomorKamar = req.NomorKamar.Trim().ToUpperInvariant();

        // Cek duplikasi, kecuali data kamar yang sedang diedit
        var exists = await _db.Kamar.AnyAsync(k =>
            k.NomorKamar.ToUpper() == nomorKamar &&
            k.Id != id);

        if (exists)
            return Conflict(new { message = "Nomor kamar sudah dipakai" });

        if (req.Status == "Nonaktif")
        {
            var adaPenghuni = await _db.Penghuni.AnyAsync(p =>
                p.KamarId == id && p.Status == "Aktif");

            if (adaPenghuni)
            {
                return Conflict(new
                {
                    message = "Kamar masih memiliki penghuni aktif, tidak bisa dinonaktifkan"
                });
            }
        }

        kamar.NomorKamar = nomorKamar;
        kamar.Tipe = req.Tipe.Trim();
        kamar.HargaPerBulan = req.HargaPerBulan;
        kamar.Fasilitas = req.Fasilitas?.Trim();
        kamar.Status = req.Status ?? kamar.Status;
        kamar.FotoPath = req.FotoPath ?? kamar.FotoPath;

        await _db.SaveChangesAsync();

        return Ok(new KamarResponse(
            kamar.Id,
            kamar.NomorKamar,
            kamar.Tipe,
            kamar.HargaPerBulan,
            kamar.Fasilitas,
            kamar.Status,
            kamar.FotoPath));
    }

    // ============================================================
    // DELETE /api/kamar/{id} (khusus Pemilik)
    // ============================================================
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Delete(int id)
    {
        var kamar = await _db.Kamar.FindAsync(id);

        if (kamar is null)
            return NotFound(new { message = "Kamar tidak ditemukan" });

        var masihAdaPenghuni = await _db.Penghuni.AnyAsync(p =>
            p.KamarId == id);

        if (masihAdaPenghuni)
        {
            return Conflict(new
            {
                message = "Kamar masih memiliki data penghuni, tidak bisa dihapus"
            });
        }

        _db.Kamar.Remove(kamar);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // ============================================================
    // Helper validasi
    // ============================================================
    private static string? Validate(KamarRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.NomorKamar))
            return "Nomor kamar wajib diisi";

        if (req.NomorKamar.Trim().Length > 10)
            return "Nomor kamar maksimal 10 karakter";

        if (string.IsNullOrWhiteSpace(req.Tipe))
            return "Tipe kamar wajib diisi";

        var tipeValid = new[] { "Standard", "Deluxe", "VIP" };

        if (!tipeValid.Contains(req.Tipe.Trim(), StringComparer.OrdinalIgnoreCase))
            return "Tipe kamar harus Standard, Deluxe, atau VIP";

        if (req.HargaPerBulan < 1 || req.HargaPerBulan > 3000000)
            return "Harga per bulan harus antara Rp1 dan Rp3.000.000";

        var status = req.Status ?? "Kosong";

        var allowed = new[] { "Kosong", "Terisi", "Nonaktif" };

        if (!allowed.Contains(status))
            return "Status harus salah satu dari: Kosong, Terisi, Nonaktif";

        return null;
    }
}
