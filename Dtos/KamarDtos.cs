namespace KosKita.Api.Dtos;

public record KamarRequest(
    string NomorKamar,
    string Tipe,
    decimal HargaPerBulan,
    string? Fasilitas,
    string? Status,
    string? FotoPath
);

public record KamarResponse(
    int Id,
    string NomorKamar,
    string Tipe,
    decimal HargaPerBulan,
    string? Fasilitas,
    string Status,
    string? FotoPath
);