namespace PaymentsService.Domain;

public class Account
{
    public Guid Id { get; private set; }
    
    public string? UserId { get; private set; }
    
    public decimal Balance { get; private set; }
    
    public DateTime CreatedAt { get; private set; }
    
    public DateTime? UpdatedAt { get; private set; }

    private Account() { }

    public Account(string userId)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Balance = 0;
        CreatedAt = DateTime.UtcNow;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException();

        Balance += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool CanWithdraw(decimal amount)
    {
        return Balance >= amount && amount > 0;
    }

    public void Withdraw(decimal amount)
    {
        if (!CanWithdraw(amount))
            throw new InvalidOperationException();

        Balance -= amount;
        UpdatedAt = DateTime.UtcNow;
    }
}
