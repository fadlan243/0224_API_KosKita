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

    public PembayaranController(
        AppDbContext db,
        IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // ============================================================
    // GET /api/pembayaran?bulan=12&tahun=2026
    // Melihat daftar pembayaran
    // ============================================================
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int? bulan,
        [FromQuery] int? tahun)
    {
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var query = _db.Pembayaran
            .Include(p => p.Penghuni)
                .ThenInclude(p => p.Kamar)
            .AsQueryable();

        // Penghuni hanya dapat melihat tagihannya sendiri.
        if (userRole == "Penghuni")
        {
            query = query.Where(p => p.Penghuni.UserId == userId);
        }

        if (bulan.HasValue)
            query = query.Where(p => p.Bulan == bulan.Value);

        if (tahun.HasValue)
            query = query.Where(p => p.Tahun == tahun.Value);

        var data = await query
            .OrderByDescending(p => p.Tahun)
            .ThenByDescending(p => p.Bulan)
            .Select(p => new PembayaranResponse(
                p.Id,
                p.PenghuniId,
                p.Penghuni.NamaLengkap,
                p.Penghuni.Kamar.NomorKamar,
                p.Bulan,
                p.Tahun,
                p.Jumlah,
                p.TanggalBayar,
                p.Status,
                p.BuktiPath,
                p.AlasanPenolakan
            ))
            .ToListAsync();

        return Ok(data);
    }

    // ============================================================
    // POST /api/pembayaran/generate
    // Khusus Pemilik
    // Membuat tagihan untuk semua penghuni aktif.
    // ============================================================
    [HttpPost("generate")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> GenerateTagihan(
        [FromBody] GenerateTagihanRequest req)
    {
        if (req.Bulan < 1 || req.Bulan > 12)
        {
            return BadRequest(new
            {
                message = "Bulan harus antara 1-12"
            });
        }

        if (req.Tahun < 2000 || req.Tahun > 9999)
        {
            return BadRequest(new
            {
                message = "Tahun tidak valid"
            });
        }

        var penghuniAktif = await _db.Penghuni
            .Include(p => p.Kamar)
            .Where(p => p.Status == "Aktif")
            .ToListAsync();

        if (!penghuniAktif.Any())
        {
            return BadRequest(new
            {
                message = "Tidak ada penghuni aktif"
            });
        }

        int created = 0;
        int skipped = 0;

        foreach (var p in penghuniAktif)
        {
            var exists = await _db.Pembayaran.AnyAsync(x =>
                x.PenghuniId == p.Id &&
                x.Bulan == req.Bulan &&
                x.Tahun == req.Tahun
            );

            if (exists)
            {
                skipped++;
                continue;
            }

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

        return Ok(new
        {
            message = $"Berhasil membuat {created} tagihan, {skipped} dilewati (sudah ada)"
        });
    }

    // ============================================================
    // POST /api/pembayaran
    // Khusus Pemilik
    // Membuat tagihan manual untuk satu penghuni (REQ-BYR-01 & 02).
    // ============================================================
    [HttpPost]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Create(
        [FromBody] CreatePembayaranRequest req)
    {
        if (req.Bulan < 1 || req.Bulan > 12)
            return BadRequest(new { message = "Bulan harus antara 1-12" });

        if (req.Tahun < 2000 || req.Tahun > 9999)
            return BadRequest(new { message = "Tahun tidak valid" });

        if (req.Jumlah <= 0)
            return BadRequest(new { message = "Jumlah pembayaran harus lebih dari 0" });

        var penghuni = await _db.Penghuni
            .Include(p => p.Kamar)
            .FirstOrDefaultAsync(p => p.Id == req.PenghuniId);

        if (penghuni == null)
            return NotFound(new { message = "Penghuni tidak ditemukan" });

        if (penghuni.Status != "Aktif")
            return BadRequest(new { message = "Tagihan hanya dapat dibuat untuk penghuni aktif" });

        var exists = await _db.Pembayaran.AnyAsync(x =>
            x.PenghuniId == req.PenghuniId &&
            x.Bulan == req.Bulan &&
            x.Tahun == req.Tahun
        );

        if (exists)
        {
            return Conflict(new
            {
                message = "Sudah ada tagihan untuk penghuni ini pada bulan dan tahun tersebut"
            });
        }

        var pembayaran = new Pembayaran
        {
            PenghuniId = req.PenghuniId,
            Bulan = req.Bulan,
            Tahun = req.Tahun,
            Jumlah = req.Jumlah,
            Status = "Belum"
        };

        _db.Pembayaran.Add(pembayaran);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Tagihan berhasil dibuat",
            id = pembayaran.Id
        });
    }

    // ============================================================
    // POST /api/pembayaran/{id}/bukti
    // Khusus Penghuni
    // Upload bukti pembayaran.
    // ============================================================
    [HttpPost("{id:int}/bukti")]
    [Authorize(Roles = "Penghuni")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> UploadBukti(
        int id,
        IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "File tidak boleh kosong"
            });
        }

        var allowedExt = new[] { ".jpg", ".jpeg", ".png" };

        var ext = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        if (!allowedExt.Contains(ext))
        {
            return BadRequest(new
            {
                message = "Format file harus .jpg/.jpeg/.png"
            });
        }

        if (file.Length > 2 * 1024 * 1024)
        {
            return BadRequest(new
            {
                message = "Ukuran file melebihi batas maksimal 2 MB"
            });
        }

        var pembayaran = await _db.Pembayaran.FindAsync(id);

        if (pembayaran == null)
        {
            return NotFound(new
            {
                message = "Pembayaran tidak ditemukan"
            });
        }

        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var penghuni = await _db.Penghuni
            .FirstOrDefaultAsync(p => p.UserId == userId);

        // Pastikan pembayaran milik penghuni yang sedang login.
        if (penghuni == null || pembayaran.PenghuniId != penghuni.Id)
        {
            return Forbid();
        }

        // Penghuni yang sudah keluar tidak boleh upload bukti.
        if (penghuni.Status != "Aktif")
        {
            return BadRequest(new
            {
                message = "Akun penghuni sudah tidak aktif dan tidak dapat mengunggah bukti pembayaran"
            });
        }

        // Bukti hanya dapat diunggah untuk tagihan berstatus Belum.
        if (pembayaran.Status != "Belum")
        {
            return BadRequest(new
            {
                message = "Bukti hanya dapat diunggah untuk tagihan berstatus Belum"
            });
        }

        var webRoot = _env.WebRootPath
            ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        var folder = Path.Combine(
            webRoot,
            "uploads",
            "pembayaran"
        );

        Directory.CreateDirectory(folder);

        var fileName = $"bukti_{id}_{DateTime.UtcNow.Ticks}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        using (var stream = System.IO.File.Create(fullPath))
        {
            await file.CopyToAsync(stream);
        }

        pembayaran.BuktiPath = $"/uploads/pembayaran/{fileName}";
        pembayaran.Status = "Menunggu";

        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Bukti berhasil diunggah",
            path = pembayaran.BuktiPath
        });
    }

    // ============================================================
    // PATCH /api/pembayaran/{id}/verify
    // Khusus Pemilik
    // Verifikasi atau tolak pembayaran.
    // ============================================================
    [HttpPatch("{id:int}/verify")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Verify(
        int id,
        [FromBody] VerifyPembayaranRequest req)
    {
        var pembayaran = await _db.Pembayaran.FindAsync(id);

        if (pembayaran == null)
        {
            return NotFound(new
            {
                message = "Pembayaran tidak ditemukan"
            });
        }

        // Hanya pembayaran Menunggu yang dapat diverifikasi.
        if (pembayaran.Status != "Menunggu")
        {
            return BadRequest(new
            {
                message = "Hanya pembayaran berstatus Menunggu yang dapat diverifikasi"
            });
        }

        if (req.Approve)
        {
            pembayaran.Status = "Lunas";
            pembayaran.TanggalBayar = DateTime.UtcNow;

            // Hapus alasan penolakan setelah pembayaran disetujui.
            pembayaran.AlasanPenolakan = null;
        }
        else
        {
            pembayaran.Status = "Belum";
            pembayaran.TanggalBayar = null;
            pembayaran.BuktiPath = null;
            pembayaran.AlasanPenolakan = null;
        }

        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = req.Approve
                ? "Pembayaran berhasil diverifikasi"
                : "Pembayaran ditolak. Penghuni dapat mengunggah ulang bukti pembayaran."
        });
    }

    // ============================================================
    // PUT /api/pembayaran/{id}
    // Khusus Pemilik
    // Edit tagihan hanya jika status Belum.
    // REQ-BYR-08
    // ============================================================
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdatePembayaranRequest req)
    {
        var p = await _db.Pembayaran.FindAsync(id);

        if (p == null)
        {
            return NotFound(new
            {
                message = "Tagihan tidak ditemukan"
            });
        }

        if (p.Status != "Belum")
        {
            return BadRequest(new
            {
                message = "Hanya tagihan Belum yang bisa diedit"
            });
        }

        if (req.Bulan < 1 || req.Bulan > 12)
        {
            return BadRequest(new
            {
                message = "Bulan harus antara 1-12"
            });
        }

        if (req.Tahun < 2000 || req.Tahun > 9999)
        {
            return BadRequest(new
            {
                message = "Tahun tidak valid"
            });
        }

        if (req.Jumlah <= 0)
        {
            return BadRequest(new
            {
                message = "Jumlah harus lebih dari 0"
            });
        }

        var duplikat = await _db.Pembayaran.AnyAsync(x =>
            x.Id != id &&
            x.PenghuniId == p.PenghuniId &&
            x.Bulan == req.Bulan &&
            x.Tahun == req.Tahun
        );

        if (duplikat)
        {
            return Conflict(new
            {
                message = "Sudah ada tagihan untuk penghuni ini di bulan/tahun tersebut"
            });
        }

        p.Bulan = req.Bulan;
        p.Tahun = req.Tahun;
        p.Jumlah = req.Jumlah;

        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Tagihan diperbarui"
        });
    }

    // ============================================================
    // DELETE /api/pembayaran/{id}
    // Khusus Pemilik
    // Hapus tagihan hanya jika status Belum.
    // ============================================================
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Delete(int id)
    {
        var pembayaran = await _db.Pembayaran.FindAsync(id);

        if (pembayaran == null)
        {
            return NotFound(new
            {
                message = "Tagihan tidak ditemukan"
            });
        }

        if (pembayaran.Status != "Belum")
        {
            return BadRequest(new
            {
                message = "Hanya tagihan berstatus Belum yang dapat dihapus"
            });
        }

        _db.Pembayaran.Remove(pembayaran);

        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Tagihan berhasil dihapus"
        });
    }

    // ============================================================
    // GET /api/pembayaran/search
    // Pencarian pembayaran.
    // REQ-BYR-13
    // ============================================================
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? nama,
        [FromQuery] int? bulan,
        [FromQuery] string? status)
    {
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var query = _db.Pembayaran
            .Include(p => p.Penghuni)
                .ThenInclude(p => p.Kamar)
            .AsQueryable();

        if (userRole == "Penghuni")
        {
            query = query.Where(p => p.Penghuni.UserId == userId);
        }

        if (!string.IsNullOrWhiteSpace(nama))
        {
            var s = nama.Trim().ToLower();

            query = query.Where(p =>
                p.Penghuni.NamaLengkap.ToLower().Contains(s)
            );
        }

        if (bulan.HasValue)
        {
            query = query.Where(p => p.Bulan == bulan.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(p => p.Status == status);
        }

        var data = await query
            .OrderByDescending(p => p.Tahun)
            .ThenByDescending(p => p.Bulan)
            .Select(p => new PembayaranResponse(
                p.Id,
                p.PenghuniId,
                p.Penghuni.NamaLengkap,
                p.Penghuni.Kamar.NomorKamar,
                p.Bulan,
                p.Tahun,
                p.Jumlah,
                p.TanggalBayar,
                p.Status,
                p.BuktiPath,
                p.AlasanPenolakan
            ))
            .ToListAsync();

        return Ok(data);
    }
}