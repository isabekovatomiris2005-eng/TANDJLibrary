using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TANDJLibrary.Identity.Application.DTOs;
using TANDJLibrary.Identity.Application.Services;
using TANDJLibrary.Identity.Application.Validators;
using TANDJLibrary.Identity.Domain.Entities;
using TANDJLibrary.Identity.Domain.Enums;
using TANDJLibrary.Identity.Infrastructure.Persistence;
using TANDJLibrary.Identity.Infrastructure.Services;

namespace TANDJLibrary.Identity.Tests;

public class RegistrationValidatorTests
{
    [Fact]
    public void RegistrationValidator_ValidEmail_Success()
    {
        var (valid, _) = RegistrationValidator.ValidateEmail("user@example.com");
        valid.Should().BeTrue();
    }

    [Fact]
    public void RegistrationValidator_InvalidEmail_Fails()
    {
        var (valid, error) = RegistrationValidator.ValidateEmail("not-an-email");
        valid.Should().BeFalse();
        error.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void RegistrationValidator_WeakPassword_Fails()
    {
        var (valid, _) = RegistrationValidator.ValidatePassword("weak");
        valid.Should().BeFalse();
    }
}

public class TokenServiceTests
{
    private readonly TokenService _tokenService = new(new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["JwtSettings:Secret"] = "TANDJLibrary-Super-Secret-Key-Min-32-Chars!!",
            ["JwtSettings:Issuer"] = "TANDJLibrary",
            ["JwtSettings:Audience"] = "TANDJLibrary"
        }).Build());

    [Fact]
    public void TokenService_GenerateJWT_ContainsCorrectClaims()
    {
        var user = User.Create("test@example.com", "hash", UserRole.User);
        var jwt = _tokenService.GenerateJwt(user);
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(jwt);
        token.Claims.Should().Contain(c => c.Type == ClaimTypes.Role && c.Value == "User");
        token.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == user.UserId.ToString());
    }

    [Fact]
    public void TokenService_GenerateJWT_ExpiresIn1Hour()
    {
        var user = User.Create("test@example.com", "hash");
        var jwt = _tokenService.GenerateJwt(user);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(jwt);
        token.ValidTo.Should().BeCloseTo(DateTime.UtcNow.AddHours(1), TimeSpan.FromMinutes(1));
    }
}

public class UserPasswordTests
{
    [Fact]
    public void User_ValidatePassword_CorrectPassword_Success()
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("Password1");
        var user = User.Create("u@test.com", hash);
        user.ValidatePassword((p, h) => BCrypt.Net.BCrypt.Verify(p, h), "Password1").Should().BeTrue();
    }

    [Fact]
    public void User_ValidatePassword_IncorrectPassword_Fails()
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("Password1");
        var user = User.Create("u@test.com", hash);
        user.ValidatePassword((p, h) => BCrypt.Net.BCrypt.Verify(p, h), "Wrong1").Should().BeFalse();
    }
}

public class IdentityIntegrationTests
{
    private static IdentityDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return new IdentityDbContext(options);
    }

    private static AuthService CreateAuthService(IdentityDbContext ctx)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["JwtSettings:Secret"] = "TANDJLibrary-Super-Secret-Key-Min-32-Chars!!"
        }).Build();
        return new AuthService(new UserRepository(ctx), new TokenService(config));
    }

    [Fact]
    public async Task RegisterUserCommand_ValidInput_CreatesUserInDatabase()
    {
        await using var ctx = CreateContext();
        var auth = CreateAuthService(ctx);
        var result = await auth.RegisterAsync(new RegisterRequest("new@example.com", "Password1"));
        result.AccessToken.Should().NotBeNullOrEmpty();
        (await ctx.Users.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task LoginUserCommand_ValidCredentials_ReturnsJWT()
    {
        await using var ctx = CreateContext();
        var auth = CreateAuthService(ctx);
        await auth.RegisterAsync(new RegisterRequest("login@example.com", "Password1"));
        var result = await auth.LoginAsync(new LoginRequest("login@example.com", "Password1"));
        result.AccessToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task RefreshTokenCommand_ValidToken_ReturnsNewJWT()
    {
        await using var ctx = CreateContext();
        var auth = CreateAuthService(ctx);
        var registered = await auth.RegisterAsync(new RegisterRequest("refresh@example.com", "Password1"));
        var refreshed = await auth.RefreshAsync(new RefreshTokenRequest(registered.RefreshToken));
        refreshed.AccessToken.Should().NotBeNullOrEmpty();
    }
}
