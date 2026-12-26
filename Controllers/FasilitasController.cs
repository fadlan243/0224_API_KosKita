using KosKita.Api.Data;
using KosKita.Api.Dtos;
using KosKita.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Controllers;

[ApiController]
[Route("api/fasilitas")]
[Authorize]
public class FasilitasController : ControllerBase
{
    private readonly AppDbContext _db;

    public FasilitasController(AppDbContext db)
    {
        _db = db;
    }

    // ============================================================
    // GET /api/fasilitas
    // Semua role yang sudah login dapat melihat daftar fasilitas.
    // ============================================================
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var data = await _db.Fasilitas
            .AsNoTracking()
            .OrderBy(f => f.NamaFasilitas)
            .Select(f => new FasilitasResponse(
                f.Id,
                f.NamaFasilitas
            ))
            .ToListAsync();

        return Ok(data);
    }

    // ============================================================
    // GET /api/fasilitas/{id}
    // ============================================================
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var fasilitas = await _db.Fasilitas
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id);

        if (fasilitas == null)
        {
            return NotFound(new
            {
                message = "Fasilitas tidak ditemukan"
            });
        }

        return Ok(new FasilitasResponse(
            fasilitas.Id,
            fasilitas.NamaFasilitas
        ));
    }

    // ============================================================
    // POST /api/fasilitas (khusus Pemilik)
    // ============================================================
    [HttpPost]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Create(
        [FromBody] FasilitasRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.NamaFasilitas))
        {
            return BadRequest(new
            {
                message = "Nama fasilitas wajib diisi"
            });
        }

        var nama = req.NamaFasilitas.Trim();

        if (nama.Length > 50)
        {
            return BadRequest(new
            {
                message = "Nama fasilitas maksimal 50 karakter"
            });
        }

        var normalized = nama.ToUpperInvariant();

        var exists = await _db.Fasilitas.AnyAsync(f =>
            f.NamaFasilitasNormalized == normalized
        );

        if (exists)
        {
            return Conflict(new
            {
                message = "Fasilitas tersebut sudah tersedia"
            });
        }

        var fasilitas = new Fasilitas
        {
            NamaFasilitas = nama,
            NamaFasilitasNormalized = normalized
        };

        _db.Fasilitas.Add(fasilitas);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Perlindungan tambahan jika dua permintaan
            // menambahkan nama yang sama secara bersamaan.
            return Conflict(new
            {
                message = "Fasilitas tersebut sudah tersedia"
            });
        }

        return CreatedAtAction(
            nameof(Get),
            new { id = fasilitas.Id },
            new FasilitasResponse(
                fasilitas.Id,
                fasilitas.NamaFasilitas
            )
        );
    }
}