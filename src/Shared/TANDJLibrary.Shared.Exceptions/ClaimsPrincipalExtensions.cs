using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TANDJLibrary.Shared.Exceptions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(raw))
            throw new UnauthorizedException("User not authenticated. Use Authorize in Swagger with the accessToken from login.");

        if (!Guid.TryParse(raw, out var userId))
            throw new UnauthorizedException("Invalid user id in token. Log in again via POST /api/auth/login and paste the new accessToken.");

        return userId;
    }
}
