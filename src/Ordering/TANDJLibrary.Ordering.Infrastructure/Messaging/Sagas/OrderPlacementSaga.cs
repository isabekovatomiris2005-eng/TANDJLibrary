using MassTransit;
using TANDJLibrary.Shared.Contracts.Events;

namespace TANDJLibrary.Ordering.Infrastructure.Messaging.Sagas;

public class OrderPlacementSagaState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public string CurrentState { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
}

public class OrderPlacementSaga : MassTransitStateMachine<OrderPlacementSagaState>
{
    public State AwaitingInventory { get; private set; } = null!;
    public State Completed { get; private set; } = null!;
    public State Failed { get; private set; } = null!;

    public Event<OrderPlacedEvent> OrderPlaced { get; private set; } = null!;
    public Event<InventoryReservedEvent> InventoryReserved { get; private set; } = null!;

    public OrderPlacementSaga()
    {
        InstanceState(x => x.CurrentState);

        Event(() => OrderPlaced, x => x.CorrelateById(ctx => ctx.Message.OrderId));
        Event(() => InventoryReserved, x => x.CorrelateById(ctx => ctx.Message.OrderId));

        Initially(
            When(OrderPlaced)
                .Then(ctx =>
                {
                    ctx.Saga.OrderId = ctx.Message.OrderId;
                    ctx.Saga.UserId = ctx.Message.UserId;
                })
                .TransitionTo(AwaitingInventory));

        During(AwaitingInventory,
            When(InventoryReserved)
                .If(ctx => ctx.Message.Success, b => b.TransitionTo(Completed))
                .If(ctx => !ctx.Message.Success, b => b.TransitionTo(Failed)));

        SetCompletedWhenFinalized();
    }
}
