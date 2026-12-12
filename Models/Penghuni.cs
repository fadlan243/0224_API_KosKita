namespace KosKita.Api.Models;

public class Penghuni
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int KamarId { get; set; }
    public string NamaLengkap { get; set; } = null!;
    public string NoHp { get; set; } = null!;
    public DateOnly TanggalMasuk { get; set; }
    public DateOnly? TanggalKeluar { get; set; }
    public string Status { get; set; } = "Aktif";

    public User User { get; set; } = null!;
    public Kamar Kamar { get; set; } = null!;
    public ICollection<Pembayaran> Pembayaran { get; set; } = new List<Pembayaran>();
    public ICollection<Keluhan> Keluhan { get; set; } = new List<Keluhan>();
}