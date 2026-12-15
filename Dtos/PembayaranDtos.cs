namespace KosKita.Api.Dtos;

public record GenerateTagihanRequest(int Bulan, int Tahun);
public record VerifyPembayaranRequest(bool Approve);
public record PembayaranResponse(
    int Id, int PenghuniId, string NamaPenghuni, string NomorKamar,
    int Bulan, int Tahun, decimal Jumlah, DateTime? TanggalBayar,
    string Status, string? BuktiPath
);

public record UpdatePembayaranRequest(
    int Bulan, int Tahun, decimal Jumlah
);