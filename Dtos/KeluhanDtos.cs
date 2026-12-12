namespace KosKita.Api.Dtos;

public record KeluhanRequest(string Judul, string Isi);
public record TanggapanRequest(string Tanggapan, string Status);
public record KeluhanResponse(
    int Id, int PenghuniId, string NamaPenghuni, string Judul,
    string Isi, string Status, string? Tanggapan, DateTime CreatedAt
);