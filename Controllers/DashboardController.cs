using System.Security.Claims;
using KosKita.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    [HttpGet("owner")]
    [Authorize(Roles = "Pemilik")]
    public async Task<IActionResult> Owner()
    {
        var totalKamar = await _db.Kamar.CountAsync();
        var terisi = await _db.Kamar.CountAsync(k => k.Status == "Terisi");
        var kosong = await _db.Kamar.CountAsync(k => k.Status == "Kosong");
        var belum = await _db.Pembayaran.CountAsync(p => p.Status == "Belum");
        var menunggu = await _db.Pembayaran.CountAsync(p => p.Status == "Menunggu");
        var keluhanBaru = await _db.Keluhan.CountAsync(k => k.Status == "Baru");
        var penghuniAktif = await _db.Penghuni.CountAsync(p => p.Status == "Aktif");
        return Ok(new { totalKamar, terisi, kosong, belum, menunggu, keluhanBaru, penghuniAktif });
    }

    [HttpGet("penghuni")]
    [Authorize(Roles = "Penghuni")]
    public async Task<IActionResult> Penghuni()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var penghuni = await _db.Penghuni.Include(p => p.Kamar)
            .FirstOrDefaultAsync(p => p.UserId == userId);
        if (penghuni is null)
            return Ok(new { adaKamar = false, tagihanBulanIni = (object?)null });

        var now = DateTime.UtcNow;
        var tagihan = await _db.Pembayaran
            .Where(p => p.PenghuniId == penghuni.Id && p.Bulan == now.Month && p.Tahun == now.Year)
            .FirstOrDefaultAsync();

        return Ok(new
        {
            adaKamar = true,
            kamar = new
            {
                id = penghuni.Kamar.Id,
                nomorKamar = penghuni.Kamar.NomorKamar,
                tipe = penghuni.Kamar.Tipe,
                hargaPerBulan = penghuni.Kamar.HargaPerBulan,
                fasilitas = penghuni.Kamar.Fasilitas
            },
            tagihanBulanIni = tagihan is null ? null : new
            {
                id = tagihan.Id,
                bulan = tagihan.Bulan,
                tahun = tagihan.Tahun,
                jumlah = tagihan.Jumlah,
                status = tagihan.Status
            }
        });
    }
}