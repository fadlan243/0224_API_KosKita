namespace KosKita.Api.Dtos;

public record UserResponse(
    int Id,
    string Nama,
    string Email,
    string Role,
    bool SudahMenempatiKamar
);