namespace KosKita.Api.Models;

public class Pembayaran
{
    public int Id { get; set; }
    public int PenghuniId { get; set; }
    public int Bulan { get; set; }
    public int Tahun { get; set; }
    public decimal Jumlah { get; set; }
    public DateTime? TanggalBayar { get; set; }
    public string Status { get; set; } = "Belum";
    public string? BuktiPath { get; set; }

    public string? AlasanPenolakan { get; set; }

    public Penghuni Penghuni { get; set; } = null!;
}