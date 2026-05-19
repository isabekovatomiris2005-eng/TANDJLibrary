using TANDJLibrary.Identity.Application.DTOs;
using TANDJLibrary.Identity.Application.Interfaces;
using TANDJLibrary.Identity.Application.Validators;
using TANDJLibrary.Identity.Domain.Entities;
using TANDJLibrary.Shared.Exceptions;

namespace TANDJLibrary.Identity.Application.Services;

public class AuthService(IUserRepository userRepository, ITokenService tokenService)
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var (emailValid, emailError) = RegistrationValidator.ValidateEmail(request.Email);
        if (!emailValid) throw new ValidationException(emailError!);

        var (pwdValid, pwdError) = RegistrationValidator.ValidatePassword(request.Password);
        if (!pwdValid) throw new ValidationException(pwdError!);

        if (await userRepository.GetByEmailAsync(request.Email, ct) is not null)
            throw new ConflictException("User already exists.");

        var user = User.Create(request.Email, BCrypt.Net.BCrypt.HashPassword(request.Password));
        await userRepository.AddAsync(user, ct);
        return await BuildAuthResponseAsync(user, ct);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, ct)
            ?? throw new UnauthorizedException("Invalid credentials.");

        if (!user.ValidatePassword((pwd, hash) => BCrypt.Net.BCrypt.Verify(pwd, hash), request.Password))
            throw new UnauthorizedException("Invalid credentials.");

        return await BuildAuthResponseAsync(user, ct);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var user = await userRepository.FindByRefreshTokenAsync(request.RefreshToken, ct)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        var token = user.RefreshTokens.First(t => t.Token == request.RefreshToken);
        if (!token.IsActive)
            throw new UnauthorizedException("Refresh token expired or revoked.");

        return await BuildAuthResponseAsync(user, ct);
    }

    public async Task RevokeAsync(Guid userId, RevokeTokenRequest request, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdWithTokensAsync(userId, ct)
            ?? throw new NotFoundException("User not found.");
        user.RevokeToken(request.RefreshToken);
        await userRepository.SaveChangesAsync(ct);
    }

    private async Task<AuthResponse> BuildAuthResponseAsync(User user, CancellationToken ct)
    {
        var jwt = tokenService.GenerateJwt(user);
        var refresh = await tokenService.GenerateRefreshTokenAsync(user, ct);
        await userRepository.AddRefreshTokenAsync(refresh, ct);
        await userRepository.SaveChangesAsync(ct);
        return new AuthResponse(jwt, refresh.Token, DateTime.UtcNow.AddHours(1),
            new UserDto(user.UserId, user.Email, user.Role));
    }
}
