namespace Shared.Messages;

public class PaymentRequestMessage
{
    public Guid OrderId { get; set; }
    
    public string? UserId { get; set; }
    
    public decimal Amount { get; set; }
}
