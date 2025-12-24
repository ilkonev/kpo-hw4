namespace PaymentsService.Domain;

public enum TransactionType
{
    Deposit,
    Withdrawal
}

public class Transaction
{
    public Guid Id { get; private set; }
    
    public Guid AccountId { get; private set; }
    
    public Guid? OrderId { get; private set; }
    
    public TransactionType Type { get; private set; }
    
    public decimal Amount { get; private set; }
    
    public DateTime CreatedAt { get; private set; }

    private Transaction() { }

    public Transaction(Guid accountId, TransactionType type, decimal amount, Guid? orderId = null)
    {
        Id = Guid.NewGuid();
        AccountId = accountId;
        Type = type;
        Amount = amount;
        OrderId = orderId;
        CreatedAt = DateTime.UtcNow;
    }
}
