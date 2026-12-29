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

            query = query.Where(p =>
                p.NamaLengkap.ToLower().Contains(s) ||
                p.NoHp.Contains(s) ||
                p.Kamar.NomorKamar.ToLower().Contains(s)
            );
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
        // 1. Cek user valid + role Penghuni
        var user = await _db.Users.FindAsync(req.UserId);
        if (user is null)
            return NotFound(new { message = "Akun User tidak ditemukan" });
        if (user.Role != "Penghuni")
            return BadRequest(new { message = "Akun harus memiliki role Penghuni" });

                // 2. Cek user belum menempati kamar aktif
        var existing = await _db.Penghuni.FirstOrDefaultAsync(p => p.UserId == req.UserId);
        if (existing is not null && existing.Status == "Aktif")
            return Conflict(new { message = "Akun ini sudah menempati kamar aktif" });

        // 3. Validasi No HP — hanya angka
        if (string.IsNullOrWhiteSpace(req.NoHp))
            return BadRequest(new { message = "No HP wajib diisi" });
        if (!req.NoHp.All(char.IsDigit))
            return BadRequest(new { message = "No HP hanya boleh angka" });

        // Validasi tanggal masuk tidak boleh di masa depan
        var hariIni = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
        if (req.TanggalMasuk > hariIni)
            return BadRequest(new { message = "Tanggal masuk tidak boleh di masa depan" });

        // 4. Cek kamar valid + Kosong
        var kamar = await _db.Kamar.FindAsync(req.KamarId);
        if (kamar is null)
            return NotFound(new { message = "Kamar tidak ditemukan" });
        if (kamar.Status != "Kosong")
            return BadRequest(new { message = "Kamar harus berstatus Kosong" });

        // 5. Buat / aktifkan lagi data Penghuni (UserId unik di tabel Penghuni)
        Penghuni penghuni;
        if (existing is not null)
        {
            existing.KamarId = req.KamarId;
            existing.NamaLengkap = user.Nama;
            existing.NoHp = req.NoHp.Trim();
            existing.TanggalMasuk = req.TanggalMasuk;
            existing.TanggalKeluar = null;
            existing.Status = "Aktif";
            penghuni = existing;
        }
        else
        {
            penghuni = new Penghuni
            {
                UserId = req.UserId,
                KamarId = req.KamarId,
                NamaLengkap = user.Nama,
                NoHp = req.NoHp.Trim(),
                TanggalMasuk = req.TanggalMasuk,
                Status = "Aktif"
            };
            _db.Penghuni.Add(penghuni);
        }
        kamar.Status = "Terisi";
        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Penghuni berhasil ditambahkan",
            penghuniId = penghuni.Id,
            userId = user.Id
        });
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
        var hariIni = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
        penghuni.TanggalKeluar = hariIni >= penghuni.TanggalMasuk ? hariIni : penghuni.TanggalMasuk;

        // Ubah status kamar kembali menjadi "Kosong"
        penghuni.Kamar.Status = "Kosong";

        await _db.SaveChangesAsync();
        return Ok(new { message = "Penghuni berhasil dikeluarkan dan kamar kembali kosong" });
    }

    // ============================================================
    // PUT /api/penghuni/{id}  (Khusus Pemilik) — Edit nama & No HP
    // REQ-PGH-07
    // ============================================================
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Update(int id, [FromBody] EditPenghuniRequest req)
    {
        var p = await _db.Penghuni.FindAsync(id);
        if (p is null) return NotFound(new { message = "Penghuni tidak ditemukan" });

        if (!string.IsNullOrWhiteSpace(req.NoHp) && !req.NoHp.All(char.IsDigit))
        return BadRequest(new { message = "No HP hanya angka" });

        if (!string.IsNullOrWhiteSpace(req.NamaLengkap)) p.NamaLengkap = req.NamaLengkap.Trim();
        if (!string.IsNullOrWhiteSpace(req.NoHp)) p.NoHp = req.NoHp.Trim();

        await _db.SaveChangesAsync();
        return Ok(new { message = "Data penghuni diperbarui" });
    }

    // ============================================================
    // PATCH /api/penghuni/{id}/pindah  (Khusus Pemilik) — Pindah kamar
    // REQ-PGH-08, PGH-16
    // ============================================================
    [HttpPatch("{id:int}/pindah")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Pindah(int id, [FromBody] PindahKamarRequest req)
    {
        var p = await _db.Penghuni.Include(x => x.Kamar).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound(new { message = "Penghuni tidak ditemukan" });
        if (p.Status != "Aktif") return BadRequest(new { message = "Penghuni sudah keluar" });
        if (req.KamarId == p.KamarId) return BadRequest(new { message = "Kamar tujuan sama dengan kamar saat ini" });

        var newKamar = await _db.Kamar.FindAsync(req.KamarId);
        if (newKamar is null) return NotFound(new { message = "Kamar tidak ditemukan" });
        if (newKamar.Status != "Kosong")
            return BadRequest(new { message = "Kamar tujuan harus Kosong" });

        p.Kamar.Status = "Kosong";
        newKamar.Status = "Terisi";
        p.KamarId = req.KamarId;

        await _db.SaveChangesAsync();
        return Ok(new { message = $"Penghuni dipindah ke kamar {newKamar.NomorKamar}" });
    }

    // ============================================================
    // PATCH /api/penghuni/{id}/keluar  (Khusus Pemilik) — Tandai keluar
    // REQ-PGH-14, PGH-15
    // ============================================================
    [HttpPatch("{id:int}/keluar")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> TandaiKeluar(int id, [FromBody] TandaiKeluarRequest? req)
    {
        var p = await _db.Penghuni.Include(x => x.Kamar).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound(new { message = "Penghuni tidak ditemukan" });
        if (p.Status != "Aktif") return BadRequest(new { message = "Penghuni sudah keluar" });

        var tanggalKeluar = req?.TanggalKeluar ?? DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
        if (tanggalKeluar < p.TanggalMasuk)
            return BadRequest(new { message = "Tanggal keluar tidak boleh lebih awal dari tanggal masuk" });

        p.Status = "Keluar";
        p.TanggalKeluar = tanggalKeluar;
        p.Kamar.Status = "Kosong";

        await _db.SaveChangesAsync();
        return Ok(new { message = "Penghuni ditandai keluar" });
    }
}