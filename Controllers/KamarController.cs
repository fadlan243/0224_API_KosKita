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
    private readonly IWebHostEnvironment _env;

    private const long MaxFotoSize = 2 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    {
        ".jpg",
        ".jpeg",
        ".png"
    };

    public KamarController(
        AppDbContext db,
        IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // ============================================================
    // GET /api/kamar?search=xxx&status=xxx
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

        var kamarList = await query
            .OrderBy(k => k.NomorKamar)
            .ToListAsync();

        var data = kamarList.Select(ToResponse).ToList();

        return Ok(data);
    }

    // ============================================================
    // GET /api/kamar/{id}
    // ============================================================
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var kamar = await _db.Kamar
            .FirstOrDefaultAsync(k => k.Id == id);

        if (kamar == null)
        {
            return NotFound(new
            {
                message = "Kamar tidak ditemukan"
            });
        }

        return Ok(ToResponse(kamar));
    }

    // ============================================================
    // POST /api/kamar
    // Khusus Pemilik.
    // ============================================================
    [HttpPost]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Create(
        [FromBody] KamarRequest req)
    {
        var err = Validate(req);

        if (err != null)
        {
            return BadRequest(new
            {
                message = err
            });
        }

        var nomorKamar = req.NomorKamar
            .Trim()
            .ToUpperInvariant();

        var exists = await _db.Kamar.AnyAsync(k =>
            k.NomorKamar.ToUpper() == nomorKamar);

        if (exists)
        {
            return Conflict(new
            {
                message = "Nomor kamar sudah dipakai"
            });
        }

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
            ToResponse(kamar));
    }

    // ============================================================
    // PUT /api/kamar/{id}
    // Khusus Pemilik.
    // ============================================================
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] KamarRequest req)
    {
        var kamar = await _db.Kamar.FindAsync(id);

        if (kamar == null)
        {
            return NotFound(new
            {
                message = "Kamar tidak ditemukan"
            });
        }

        var err = Validate(req);

        if (err != null)
        {
            return BadRequest(new
            {
                message = err
            });
        }

        var nomorKamar = req.NomorKamar
            .Trim()
            .ToUpperInvariant();

        var exists = await _db.Kamar.AnyAsync(k =>
            k.NomorKamar.ToUpper() == nomorKamar &&
            k.Id != id);

        if (exists)
        {
            return Conflict(new
            {
                message = "Nomor kamar sudah dipakai"
            });
        }

        if (req.Status == "Nonaktif")
        {
            var adaPenghuni = await _db.Penghuni.AnyAsync(p =>
                p.KamarId == id &&
                p.Status == "Aktif");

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

        return Ok(ToResponse(kamar));
    }

    // ============================================================
    // DELETE /api/kamar/{id}
    // Khusus Pemilik.
    // ============================================================
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Delete(int id)
    {
        var kamar = await _db.Kamar
            .FirstOrDefaultAsync(k => k.Id == id);

        if (kamar == null)
        {
            return NotFound(new
            {
                message = "Kamar tidak ditemukan"
            });
        }

        var masihAdaPenghuni = await _db.Penghuni.AnyAsync(p =>
            p.KamarId == id);

        if (masihAdaPenghuni)
        {
            return Conflict(new
            {
                message = "Kamar masih memiliki data penghuni, tidak bisa dihapus"
            });
        }

        var fotoPath = kamar.FotoPath;

        _db.Kamar.Remove(kamar);
        await _db.SaveChangesAsync();

        // Hapus file setelah data kamar berhasil dihapus.
        DeletePhysicalFoto(fotoPath);

        return NoContent();
    }

    // ============================================================
    // POST /api/kamar/{id}/foto
    // Upload atau mengganti satu foto kamar.
    // Khusus Pemilik.
    // ============================================================
    [HttpPost("{id:int}/foto")]
    [Authorize(Roles = "Pemilik")]
    [RequestSizeLimit(3 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 3 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadFoto(
        int id,
        IFormFile file)
    {
        var kamar = await _db.Kamar.FindAsync(id);

        if (kamar == null)
        {
            return NotFound(new
            {
                message = "Kamar tidak ditemukan"
            });
        }

        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "File foto wajib dipilih"
            });
        }

        if (file.Length > MaxFotoSize)
        {
            return BadRequest(new
            {
                message = "Ukuran foto maksimal 2 MB"
            });
        }

        var ext = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        if (!AllowedExtensions.Contains(ext))
        {
            return BadRequest(new
            {
                message = "Format foto harus JPG, JPEG, atau PNG"
            });
        }

        var validImage = await IsValidImageSignature(file, ext);

        if (!validImage)
        {
            return BadRequest(new
            {
                message = "Isi file tidak sesuai dengan format gambar"
            });
        }

        var folder = GetKamarUploadFolder();

        Directory.CreateDirectory(folder);

        var fileName = $"kamar_{id}_{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        var fotoPathBaru = $"/uploads/kamar/{fileName}";
        var fotoPathLama = kamar.FotoPath;

        try
        {
            await using (var stream = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                await file.CopyToAsync(stream);
            }

            kamar.FotoPath = fotoPathBaru;

            await _db.SaveChangesAsync();

            // Foto lama dibersihkan setelah foto baru berhasil disimpan.
            if (!string.Equals(
                fotoPathLama,
                fotoPathBaru,
                StringComparison.OrdinalIgnoreCase))
            {
                DeletePhysicalFoto(fotoPathLama);
            }

            return Ok(new
            {
                message = "Foto kamar berhasil diunggah",
                data = new
                {
                    kamar.Id,
                    kamar.FotoPath
                }
            });
        }
        catch
        {
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            throw;
        }
    }

    // ============================================================
    // Helper response
    // ============================================================
    private static KamarResponse ToResponse(Kamar kamar)
    {
        return new KamarResponse(
            kamar.Id,
            kamar.NomorKamar,
            kamar.Tipe,
            kamar.HargaPerBulan,
            kamar.Fasilitas,
            kamar.Status,
            kamar.FotoPath
        );
    }

    // ============================================================
    // Helper lokasi folder upload
    // ============================================================
    private string GetKamarUploadFolder()
    {
        var webRoot = _env.WebRootPath
            ?? Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot"
            );

        return Path.Combine(
            webRoot,
            "uploads",
            "kamar"
        );
    }

    // ============================================================
    // Helper validasi signature gambar
    // ============================================================
    private static async Task<bool> IsValidImageSignature(
        IFormFile file,
        string ext)
    {
        var header = new byte[8];

        await using var stream = file.OpenReadStream();

        var bytesRead = await stream.ReadAsync(
            header.AsMemory(0, header.Length)
        );

        var isJpeg =
            bytesRead >= 3 &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF;

        var isPng =
            bytesRead >= 8 &&
            header[0] == 0x89 &&
            header[1] == 0x50 &&
            header[2] == 0x4E &&
            header[3] == 0x47 &&
            header[4] == 0x0D &&
            header[5] == 0x0A &&
            header[6] == 0x1A &&
            header[7] == 0x0A;

        if (ext == ".png")
            return isPng;

        if (ext == ".jpg" || ext == ".jpeg")
            return isJpeg;

        return false;
    }

    // ============================================================
    // Helper hapus file fisik.
    // Hanya file di wwwroot/uploads/kamar yang boleh dihapus.
    // ============================================================
    private void DeletePhysicalFoto(string? fotoPath)
    {
        if (string.IsNullOrWhiteSpace(fotoPath))
            return;

        var webRoot = _env.WebRootPath
            ?? Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot"
            );

        var uploadFolder = Path.GetFullPath(
            Path.Combine(webRoot, "uploads", "kamar")
        ) + Path.DirectorySeparatorChar;

        var relativePath = fotoPath
            .TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.GetFullPath(
            Path.Combine(webRoot, relativePath)
        );

        if (!fullPath.StartsWith(
            uploadFolder,
            StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }

    // ============================================================
    // Helper validasi kamar
    // ============================================================
    private static string? Validate(KamarRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.NomorKamar))
        {
            return "Nomor kamar wajib diisi";
        }

        if (req.NomorKamar.Trim().Length > 20)
        {
            return "Nomor kamar maksimal 20 karakter";
        }

        if (string.IsNullOrWhiteSpace(req.Tipe))
        {
            return "Tipe kamar wajib diisi";
        }

        var tipeValid = new[]
        {
            "Standard",
            "Deluxe",
            "VIP"
        };

        if (!tipeValid.Contains(
            req.Tipe.Trim(),
            StringComparer.OrdinalIgnoreCase))
        {
            return "Tipe kamar harus Standard, Deluxe, atau VIP";
        }

        if (req.HargaPerBulan <= 0)
        {
            return "Harga per bulan harus lebih dari Rp0";
        }

        var status = req.Status ?? "Kosong";

        var allowed = new[]
        {
            "Kosong",
            "Terisi",
            "Nonaktif"
        };

        if (!allowed.Contains(status))
        {
            return "Status harus salah satu dari: Kosong, Terisi, Nonaktif";
        }

        return null;
    }
}