namespace TANDJLibrary.Shared.Contracts.Events;

public record OrderPlacedEvent
{
    public Guid OrderId { get; init; }
    public Guid UserId { get; init; }
    public Guid[] BookIds { get; init; } = [];
    public int[] Quantities { get; init; } = [];
    public decimal TotalPrice { get; init; }
}
