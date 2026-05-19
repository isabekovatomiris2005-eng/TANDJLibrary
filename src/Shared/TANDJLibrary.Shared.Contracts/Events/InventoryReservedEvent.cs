namespace TANDJLibrary.Shared.Contracts.Events;

public record InventoryReservedEvent
{
    public Guid OrderId { get; init; }
    public bool Success { get; init; }
    public string? Reason { get; init; }
}
