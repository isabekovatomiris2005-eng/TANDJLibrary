using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TANDJLibrary.Identity.Application.Interfaces;
using TANDJLibrary.Identity.Domain.Entities;

namespace TANDJLibrary.Identity.Infrastructure.Services;

public class TokenService(IConfiguration configuration) : ITokenService
{
    public string GenerateJwt(User user)
    {
        var secret = configuration["JwtSettings:Secret"] ?? "TANDJLibrary-Super-Secret-Key-Min-32-Chars!!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: configuration["JwtSettings:Issuer"] ?? "TANDJLibrary",
            audience: configuration["JwtSettings:Audience"] ?? "TANDJLibrary",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public Task<RefreshToken> GenerateRefreshTokenAsync(User user, CancellationToken ct = default) =>
        Task.FromResult(user.CreateRefreshToken());
}
