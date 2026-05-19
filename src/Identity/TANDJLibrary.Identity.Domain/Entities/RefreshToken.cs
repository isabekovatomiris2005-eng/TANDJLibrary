namespace TANDJLibrary.Identity.Domain.Entities;

public class RefreshToken
{
    public Guid TokenId { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public bool IsRevoked { get; set; }

    public bool IsActive => !IsRevoked && ExpiryDate > DateTime.UtcNow;
}
