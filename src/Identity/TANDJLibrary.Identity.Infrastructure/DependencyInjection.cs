using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TANDJLibrary.Identity.Application.Interfaces;
using TANDJLibrary.Identity.Application.Services;
using TANDJLibrary.Identity.Infrastructure.Persistence;
using TANDJLibrary.Identity.Infrastructure.Services;

namespace TANDJLibrary.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<IdentityDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<AuthService>();

        return services;
    }
}
