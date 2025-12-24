namespace OrdersService.Domain;

public class Order
{
    public Guid Id { get; private set; }
    
    public string? UserId { get; private set; }
    
    public string? Description { get; private set; }
    
    public decimal Amount { get; private set; }
    
    public OrderStatus Status { get; private set; }
    
    public DateTime CreatedAt { get; private set; }
    
    public DateTime? UpdatedAt { get; private set; }

    private Order() { }

    public Order(string userId, string description, decimal amount)
    {
        Id = Guid.NewGuid();
        UserId = userId ?? throw new ArgumentNullException(nameof(userId));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Amount = amount;
        Status = OrderStatus.Created;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkPaymentProcessing()
    {
        if (Status != OrderStatus.Created)
            throw new InvalidOperationException();

        Status = OrderStatus.PaymentProcessing;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkPaymentCompleted()
    {
        if (Status != OrderStatus.PaymentProcessing)
            throw new InvalidOperationException();

        Status = OrderStatus.PaymentCompleted;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkPaymentFailed()
    {
        if (Status != OrderStatus.PaymentProcessing)
            throw new InvalidOperationException();

        Status = OrderStatus.PaymentFailed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.PaymentCompleted)
            throw new InvalidOperationException();

        Status = OrderStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }
}
