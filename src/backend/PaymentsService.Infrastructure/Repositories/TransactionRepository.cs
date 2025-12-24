using Microsoft.EntityFrameworkCore;
using PaymentsService.Application.Repositories;
using PaymentsService.Domain;
using PaymentsService.Infrastructure.Persistence;

namespace PaymentsService.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly PaymentsDbContext _context;

    public TransactionRepository(PaymentsDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Transaction transaction)
    {
        await _context.Transactions.AddAsync(transaction);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByAccountIdAsync(Guid accountId)
    {
        return await _context.Transactions
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }
}
