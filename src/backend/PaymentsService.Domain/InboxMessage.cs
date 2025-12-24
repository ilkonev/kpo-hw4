namespace PaymentsService.Domain;

public class InboxMessage
{
    public Guid Id { get; private set; }
    public string? MessageId { get; private set; }
    public string? Type { get; private set; }
    public string? Data { get; private set; }
    public DateTime ReceivedAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }

    private InboxMessage() { }

    public InboxMessage(string messageId, string type, string data)
    {
        Id = Guid.NewGuid();
        MessageId = messageId;
        Type = type;
        Data = data;
        ReceivedAt = DateTime.UtcNow;
    }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTime.UtcNow;
    }
}
