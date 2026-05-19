using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TANDJLibrary.Ordering.Application.Interfaces;
using TANDJLibrary.Ordering.Application.Services;
using TANDJLibrary.Ordering.Infrastructure.Catalog;
using TANDJLibrary.Ordering.Infrastructure.Messaging.Consumers;
using TANDJLibrary.Ordering.Infrastructure.Messaging.Sagas;
using TANDJLibrary.Ordering.Infrastructure.Persistence;

namespace TANDJLibrary.Ordering.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderingInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<OrderingDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IOrderingRepository, OrderingRepository>();
        services.AddScoped<OrderService>();
        services.AddHttpClient<IBookCatalogClient, HttpBookCatalogClient>();

        services.AddMassTransit(x =>
        {
            x.AddConsumer<InventoryReservedConsumer>();
            x.AddSagaStateMachine<OrderPlacementSaga, OrderPlacementSagaState>()
                .InMemoryRepository();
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
