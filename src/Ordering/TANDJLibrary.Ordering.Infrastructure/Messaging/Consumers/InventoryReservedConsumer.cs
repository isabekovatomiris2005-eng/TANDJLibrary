using MassTransit;
using TANDJLibrary.Ordering.Application.Services;
using TANDJLibrary.Shared.Contracts.Events;

namespace TANDJLibrary.Ordering.Infrastructure.Messaging.Consumers;

public class InventoryReservedConsumer(OrderService orderService) : IConsumer<InventoryReservedEvent>
{
    public async Task Consume(ConsumeContext<InventoryReservedEvent> context)
    {
        var msg = context.Message;
        if (msg.Success)
            await orderService.CompleteOrderAsync(msg.OrderId);
        else
            await orderService.FailOrderAsync(msg.OrderId, msg.Reason ?? "Inventory reservation failed");
    }
}
