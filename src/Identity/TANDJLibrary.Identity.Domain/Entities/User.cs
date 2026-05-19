using TANDJLibrary.Identity.Domain.Enums;
using TANDJLibrary.Identity.Domain.ValueObjects;

namespace TANDJLibrary.Identity.Domain.Entities;

public class User
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CreatedDate { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public static User Create(string email, string passwordHash, UserRole role = UserRole.User)
    {
        _ = new Email(email);
        return new User
        {
            UserId = Guid.NewGuid(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            Role = role,
            CreatedDate = DateTime.UtcNow
        };
    }

    public bool ValidatePassword(Func<string, string, bool> verify, string password) =>
        verify(password, PasswordHash);

    public RefreshToken CreateRefreshToken(int daysValid = 7) => new()
    {
        TokenId = Guid.NewGuid(),
        UserId = UserId,
        Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
        ExpiryDate = DateTime.UtcNow.AddDays(daysValid),
        IsRevoked = false
    };

    public void RevokeToken(string token)
    {
        var refresh = RefreshTokens.FirstOrDefault(t => t.Token == token);
        if (refresh is not null)
            refresh.IsRevoked = true;
    }
}
