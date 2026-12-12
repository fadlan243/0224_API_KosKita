namespace KosKita.Api.Dtos;

public record RegisterRequest(string Nama, string Email, string Password, string? Role);
public record LoginRequest(string Email, string Password);
public record RefreshRequest(string RefreshToken);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    string Role,
    int UserId,
    string Nama
);