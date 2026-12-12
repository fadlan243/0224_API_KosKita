namespace KosKita.Api.Models;

public class RefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Token { get; set; } = null!;
    public DateTime ExpiredAt { get; set; }
    public bool IsRevoked { get; set; } = false;

    public User User { get; set; } = null!;
}