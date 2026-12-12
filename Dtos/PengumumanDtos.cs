namespace KosKita.Api.Dtos;

public record PengumumanRequest(string Judul, string Isi);
public record PengumumanResponse(
    int Id, string Judul, string Isi, DateTime CreatedAt,
    int CreatedBy, string NamaPembuat
);