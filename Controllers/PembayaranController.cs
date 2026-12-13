using System.Security.Claims;
using KosKita.Api.Data;
using KosKita.Api.Dtos;
using KosKita.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Controllers;

[ApiController]
[Route("api/pembayaran")]
[Authorize]
public class PembayaranController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public PembayaranController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // ============================================================
    // GET /api/pembayaran?bulan=12&tahun=2026
    // ============================================================
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int? bulan, [FromQuery] int? tahun)
    {
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _db.Pembayaran
            .Include(p => p.Penghuni)
                .ThenInclude(p => p.Kamar)
            .AsQueryable();

        // Filter berdasarkan role
        if (userRole == "Penghuni")
        {
            query = query.Where(p => p.Penghuni.UserId == userId);
        }

        // Filter bulan/tahun (opsional)
        if (bulan.HasValue) query = query.Where(p => p.Bulan == bulan.Value);
        if (tahun.HasValue) query = query.Where(p => p.Tahun == tahun.Value);

        var data = await query
            .OrderByDescending(p => p.Tahun)
            .ThenByDescending(p => p.Bulan)
            .Select(p => new PembayaranResponse(
                p.Id, p.PenghuniId, p.Penghuni.NamaLengkap, p.Penghuni.Kamar.NomorKamar,
                p.Bulan, p.Tahun, p.Jumlah, p.TanggalBayar,
                p.Status, p.BuktiPath))
            .ToListAsync();

        return Ok(data);
    }

    // ============================================================
    // POST /api/pembayaran/generate (Khusus Pemilik)
    // Membuat tagihan untuk semua penghuni aktif di bulan tertentu
    // ============================================================
    [HttpPost("generate")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> GenerateTagihan([FromBody] GenerateTagihanRequest req)
    {
        if (req.Bulan < 1 || req.Bulan > 12)
            return BadRequest(new { message = "Bulan harus antara 1-12" });

        // Ambil semua penghuni aktif
        var penghuniAktif = await _db.Penghuni
            .Include(p => p.Kamar)
            .Where(p => p.Status == "Aktif")
            .ToListAsync();

        if (!penghuniAktif.Any())
            return BadRequest(new { message = "Tidak ada penghuni aktif" });

        int created = 0, skipped = 0;

        foreach (var p in penghuniAktif)
        {
            // Cek apakah tagihan bulan ini sudah ada
            var exists = await _db.Pembayaran.AnyAsync(x =>
                x.PenghuniId == p.Id && x.Bulan == req.Bulan && x.Tahun == req.Tahun);

            if (exists) { skipped++; continue; }

            _db.Pembayaran.Add(new Pembayaran
            {
                PenghuniId = p.Id,
                Bulan = req.Bulan,
                Tahun = req.Tahun,
                Jumlah = p.Kamar.HargaPerBulan,
                Status = "Belum"
            });
            created++;
        }

        await _db.SaveChangesAsync();

        return Ok(new { message = $"Berhasil membuat {created} tagihan, {skipped} dilewati (sudah ada)" });
    }

    // ============================================================
    // POST /api/pembayaran/{id}/bukti (Khusus Penghuni)
    // Upload bukti transfer
    // ============================================================
    [HttpPost("{id:int}/bukti")]
    [Authorize(Roles = "Penghuni")]
    [RequestSizeLimit(5 * 1024 * 1024)] // Max 5 MB
    public async Task<IActionResult> UploadBukti(int id, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "File tidak boleh kosong" });

        var allowedExt = new[] { ".jpg", ".jpeg", ".png" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExt.Contains(ext))
            return BadRequest(new { message = "Format file harus .jpg/.jpeg/.png" });

        var pembayaran = await _db.Pembayaran.FindAsync(id);
        if (pembayaran is null) return NotFound(new { message = "Pembayaran tidak ditemukan" });

        // Pastikan penghuni hanya bisa upload bukti untuk tagihannya sendiri
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var penghuni = await _db.Penghuni.FirstOrDefaultAsync(p => p.UserId == userId);
        if (penghuni is null || pembayaran.PenghuniId != penghuni.Id)
            return Forbid();

        // Simpan file
        var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "pembayaran");
        Directory.CreateDirectory(folder);

        var fileName = $"bukti_{id}_{DateTime.UtcNow.Ticks}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        using (var stream = System.IO.File.Create(fullPath))
        {
            await file.CopyToAsync(stream);
        }

        // Update database
        pembayaran.BuktiPath = $"/uploads/pembayaran/{fileName}";
        pembayaran.Status = "Menunggu";
        await _db.SaveChangesAsync();

        return Ok(new { message = "Bukti berhasil diunggah", path = pembayaran.BuktiPath });
    }

    // ============================================================
    // PATCH /api/pembayaran/{id}/verify (Khusus Pemilik)
    // Verifikasi / tolak pembayaran
    // ============================================================
    [HttpPatch("{id:int}/verify")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Verify(int id, [FromBody] VerifyPembayaranRequest req)
    {
        var pembayaran = await _db.Pembayaran.FindAsync(id);
        if (pembayaran is null) return NotFound(new { message = "Pembayaran tidak ditemukan" });

        if (req.Approve)
        {
            pembayaran.Status = "Lunas";
            pembayaran.TanggalBayar = DateTime.UtcNow;
        }
        else
        {
            pembayaran.Status = "Belum";
            pembayaran.BuktiPath = null;
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = req.Approve ? "Pembayaran diverifikasi" : "Pembayaran ditolak" });
    }
}