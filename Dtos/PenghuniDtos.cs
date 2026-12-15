namespace KosKita.Api.Dtos;

public record PenghuniRequest(
    int KamarId,
    string NamaLengkap,
    string NoHp,
    string Email,       // Tambahan untuk akun login
    string Password,    // Tambahan untuk akun login
    DateOnly TanggalMasuk
);

public record UpdatePenghuniRequest(
    int KamarId,
    string NamaLengkap,
    string NoHp,
    string Status,
    DateOnly? TanggalKeluar
);

public record PenghuniResponse(
    int Id, int UserId, int KamarId, string NamaLengkap, string NoHp,
    DateOnly TanggalMasuk, DateOnly? TanggalKeluar, string Status,
    string NomorKamar, string Email
);

public record PindahKamarRequest(int KamarId);
public record TandaiKeluarRequest(DateOnly? TanggalKeluar);
public record EditPenghuniRequest(string? NamaLengkap, string? NoHp);