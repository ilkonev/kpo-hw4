namespace Shared.Messages;

public class PaymentFailedMessage
{
    public Guid OrderId { get; set; }
    
    public string? UserId { get; set; }
    
    public decimal Amount { get; set; }
    
    public string? Reason { get; set; }
    
    public DateTime ProcessedAt { get; set; }
}
