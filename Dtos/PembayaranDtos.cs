namespace KosKita.Api.Dtos;

public record GenerateTagihanRequest(
    int Bulan,
    int Tahun
);

public record VerifyPembayaranRequest(
    bool Approve,
    string? AlasanPenolakan = null
);

public record PembayaranResponse(
    int Id,
    int PenghuniId,
    string NamaPenghuni,
    string NomorKamar,
    int Bulan,
    int Tahun,
    decimal Jumlah,
    DateTime? TanggalBayar,
    string Status,
    string? BuktiPath,
    string? AlasanPenolakan
);

public record UpdatePembayaranRequest(
    int Bulan,
    int Tahun,
    decimal Jumlah
);

public record CreatePembayaranRequest(
    int PenghuniId,
    int Bulan,
    int Tahun,
    decimal Jumlah
);