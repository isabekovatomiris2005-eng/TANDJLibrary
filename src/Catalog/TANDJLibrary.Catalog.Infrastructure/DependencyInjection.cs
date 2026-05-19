using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TANDJLibrary.Catalog.Application.Interfaces;
using TANDJLibrary.Catalog.Application.Services;
using TANDJLibrary.Catalog.Infrastructure.Caching;
using TANDJLibrary.Catalog.Infrastructure.Messaging.Consumers;
using TANDJLibrary.Catalog.Infrastructure.Persistence;

namespace TANDJLibrary.Catalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CatalogDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        var redisConnection = configuration["Redis:ConnectionString"] ?? "localhost:6379";
        services.AddStackExchangeRedisCache(o => o.Configuration = redisConnection);

        services.AddScoped<ICatalogRepository, CatalogRepository>();
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<CatalogService>();

        services.AddMassTransit(x =>
        {
            x.AddConsumer<ReserveInventoryConsumer>();
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMQ:Host"] ?? "localhost", h =>
                {
                    h.Username(configuration["RabbitMQ:Username"] ?? "guest");
                    h.Password(configuration["RabbitMQ:Password"] ?? "guest");
                });
                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
