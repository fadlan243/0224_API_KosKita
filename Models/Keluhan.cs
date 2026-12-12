namespace KosKita.Api.Models;

public class Keluhan
{
    public int Id { get; set; }
    public int PenghuniId { get; set; }
    public string Judul { get; set; } = null!;
    public string Isi { get; set; } = null!;
    public string Status { get; set; } = "Baru";
    public string? Tanggapan { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Penghuni Penghuni { get; set; } = null!;
}