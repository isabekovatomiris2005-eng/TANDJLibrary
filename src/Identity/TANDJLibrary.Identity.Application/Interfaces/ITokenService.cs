using TANDJLibrary.Identity.Application.DTOs;
using TANDJLibrary.Identity.Domain.Entities;

namespace TANDJLibrary.Identity.Application.Interfaces;

public interface ITokenService
{
    string GenerateJwt(User user);
    Task<RefreshToken> GenerateRefreshTokenAsync(User user, CancellationToken ct = default);
}
