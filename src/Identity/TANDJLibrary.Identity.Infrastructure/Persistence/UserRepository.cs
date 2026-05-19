using Microsoft.EntityFrameworkCore;
using TANDJLibrary.Identity.Application.Interfaces;
using TANDJLibrary.Identity.Domain.Entities;

namespace TANDJLibrary.Identity.Infrastructure.Persistence;

public class UserRepository(IdentityDbContext context) : IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await context.Users.FirstOrDefaultAsync(u => u.Email == email.Trim().ToLowerInvariant(), ct);

    public async Task<User?> GetByIdAsync(Guid userId, CancellationToken ct = default) =>
        await context.Users.FindAsync([userId], ct);

    public async Task<User?> GetByIdWithTokensAsync(Guid userId, CancellationToken ct = default) =>
        await context.Users.Include(u => u.RefreshTokens).FirstOrDefaultAsync(u => u.UserId == userId, ct);

    public async Task<User?> FindByRefreshTokenAsync(string refreshToken, CancellationToken ct = default) =>
        await context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == refreshToken), ct);

    public async Task AddAsync(User user, CancellationToken ct = default) =>
        await context.Users.AddAsync(user, ct);

    public async Task AddRefreshTokenAsync(RefreshToken token, CancellationToken ct = default) =>
        await context.RefreshTokens.AddAsync(token, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
