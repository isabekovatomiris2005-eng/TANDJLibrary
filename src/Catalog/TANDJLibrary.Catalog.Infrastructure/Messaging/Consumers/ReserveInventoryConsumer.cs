using MassTransit;
using TANDJLibrary.Catalog.Application.Services;
using TANDJLibrary.Shared.Contracts.Events;

namespace TANDJLibrary.Catalog.Infrastructure.Messaging.Consumers;

public class ReserveInventoryConsumer(CatalogService catalogService, IPublishEndpoint publishEndpoint)
    : IConsumer<OrderPlacedEvent>
{
    public async Task Consume(ConsumeContext<OrderPlacedEvent> context)
    {
        var msg = context.Message;
        try
        {
            await catalogService.ReserveInventoryAsync(msg.OrderId, msg.BookIds, msg.Quantities);
            await publishEndpoint.Publish(new InventoryReservedEvent
            {
                OrderId = msg.OrderId,
                Success = true
            });
        }
        catch (Exception ex)
        {
            await publishEndpoint.Publish(new InventoryReservedEvent
            {
                OrderId = msg.OrderId,
                Success = false,
                Reason = ex.Message
            });
        }
    }
}
