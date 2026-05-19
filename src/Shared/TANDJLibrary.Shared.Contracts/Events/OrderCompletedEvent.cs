namespace TANDJLibrary.Shared.Contracts.Events;

public record OrderCompletedEvent
{
    public Guid OrderId { get; init; }
    public Guid UserId { get; init; }
    public DateTime CompletionDate { get; init; }
}
