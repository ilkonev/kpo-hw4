namespace Shared.Messages;

public class PaymentCompletedMessage
{
    public Guid OrderId { get; set; }
    
    public string? UserId { get; set; }
    
    public decimal Amount { get; set; }
    
    public DateTime ProcessedAt { get; set; }
}
