using System.Security.Claims;
using KosKita.Api.Data;
using KosKita.Api.Dtos;
using KosKita.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Controllers;

[ApiController]
[Route("api/penghuni")]
[Authorize]
public class PenghuniController : ControllerBase
{
    private readonly AppDbContext _db;

    public PenghuniController(AppDbContext db) => _db = db;

    // ============================================================
    // GET /api/penghuni?search=xxx
    // List semua penghuni (Pemilik bisa lihat semua, Penghuni hanya bisa lihat dirinya sendiri)
    // ============================================================
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search)
    {
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _db.Penghuni
            .Include(p => p.Kamar)
            .Include(p => p.User)
            .AsQueryable();

        // Jika yang login Penghuni, batasi hanya melihat datanya sendiri
        if (userRole == "Penghuni")
        {
            query = query.Where(p => p.UserId == userId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(p => p.NamaLengkap.ToLower().Contains(s) || p.NoHp.Contains(s));
        }

        var data = await query
            .OrderBy(p => p.NamaLengkap)
            .Select(p => new PenghuniResponse(
                p.Id, p.UserId, p.KamarId, p.NamaLengkap, p.NoHp,
                p.TanggalMasuk, p.TanggalKeluar, p.Status,
                p.Kamar.NomorKamar, p.User.Email))
            .ToListAsync();

        return Ok(data);
    }

    // ============================================================
    // POST /api/penghuni (Pemilik membuat data penghuni sekaligus akun login-nya)
    // ============================================================
    [HttpPost]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Create([FromBody] PenghuniRequest req)
    {
        // 1. Validasi input
        if (string.IsNullOrWhiteSpace(req.NamaLengkap) || string.IsNullOrWhiteSpace(req.NoHp))
            return BadRequest(new { message = "Nama dan No HP wajib diisi" });

        // 2. Cek apakah kamar valid dan masih kosong
        var kamar = await _db.Kamar.FindAsync(req.KamarId);
        if (kamar is null) return NotFound(new { message = "Kamar tidak ditemukan" });
        if (kamar.Status != "Kosong") return BadRequest(new { message = "Kamar sudah terisi atau nonaktif" });

        // 3. Cek apakah sudah ada penghuni aktif di kamar itu
        var adaPenghuni = await _db.Penghuni.AnyAsync(p => p.KamarId == req.KamarId && p.Status == "Aktif");
        if (adaPenghuni) return Conflict(new { message = "Kamar ini sudah dihuni oleh orang lain" });

        // 4. Buat akun User untuk Penghuni baru
        var email = req.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict(new { message = "Email sudah terdaftar" });

        var userBaru = new User
        {
            Nama = req.NamaLengkap,
            Email = email,
            PasswordHash = KosKita.Api.Services.PasswordHasher.Hash(req.Password),
            Role = "Penghuni",
            CreatedAt = DateTime.UtcNow
        };
        _db.Users.Add(userBaru);
        await _db.SaveChangesAsync(); // Simpan dulu untuk mendapatkan UserId

        // 5. Buat data Penghuni
        var penghuni = new Penghuni
        {
            UserId = userBaru.Id,
            KamarId = req.KamarId,
            NamaLengkap = req.NamaLengkap.Trim(),
            NoHp = req.NoHp.Trim(),
            TanggalMasuk = req.TanggalMasuk,
            Status = "Aktif"
        };
        _db.Penghuni.Add(penghuni);

        // 6. Ubah status kamar menjadi "Terisi"
        kamar.Status = "Terisi";

        await _db.SaveChangesAsync();

        return Ok(new { message = "Penghuni berhasil ditambahkan", penghuniId = penghuni.Id, userId = userBaru.Id });
    }

    // ============================================================
    // DELETE /api/penghuni/{id} (Mengeluarkan penghuni & mengosongkan kamar)
    // ============================================================
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Delete(int id)
    {
        var penghuni = await _db.Penghuni.Include(p => p.Kamar).FirstOrDefaultAsync(p => p.Id == id);
        if (penghuni is null) return NotFound(new { message = "Data penghuni tidak ditemukan" });

        // Set status penghuni menjadi "Keluar" dan catat tanggal keluar
        penghuni.Status = "Keluar";
        // Ambil tanggal hari ini, tapi jika tanggal masuk di masa depan, gunakan tanggal masuk
        var hariIni = DateOnly.FromDateTime(DateTime.UtcNow);
        penghuni.TanggalKeluar = hariIni >= penghuni.TanggalMasuk ? hariIni : penghuni.TanggalMasuk;

        // Ubah status kamar kembali menjadi "Kosong"
        penghuni.Kamar.Status = "Kosong";

        await _db.SaveChangesAsync();
        return Ok(new { message = "Penghuni berhasil dikeluarkan dan kamar kembali kosong" });
    }
}