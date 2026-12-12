namespace KosKita.Api.Models;

public class Pengumuman
{
    public int Id { get; set; }
    public string Judul { get; set; } = null!;
    public string Isi { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedBy { get; set; }

    public User User { get; set; } = null!;
}