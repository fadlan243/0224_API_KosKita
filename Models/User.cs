namespace KosKita.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Nama { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Role { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Penghuni> DataPenghuni { get; set; } = new List<Penghuni>();
    public ICollection<Pengumuman> PengumumanDibuat { get; set; } = new List<Pengumuman>();
}