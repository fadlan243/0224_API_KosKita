namespace KosKita.Api.Models;

public class Fasilitas
{
    public int Id { get; set; }

    public string NamaFasilitas { get; set; } = null!;

    // Digunakan untuk mencegah duplikasi tanpa membedakan huruf besar/kecil.
    public string NamaFasilitasNormalized { get; set; } = null!;
}