namespace KosKita.Api.Models;

public class Kamar
{
    public int Id { get; set; }

    public string NomorKamar { get; set; } = null!;

    public string Tipe { get; set; } = null!;

    public decimal HargaPerBulan { get; set; }

    public string? Fasilitas { get; set; }

    public string Status { get; set; } = "Kosong";

    // Foto utama / foto lama untuk kompatibilitas.
    public string? FotoPath { get; set; }

    public ICollection<Penghuni> Penghuni { get; set; }
        = new List<Penghuni>();

    // Koleksi foto tambahan.
}