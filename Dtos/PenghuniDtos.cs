namespace KosKita.Api.Dtos;

public record PenghuniRequest(
    int UserId,
    int KamarId,
    string NamaLengkap,
    string NoHp,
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