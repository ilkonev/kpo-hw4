using PaymentsService.Domain;

namespace PaymentsService.Application.Repositories;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);
    
    Task<IEnumerable<Transaction>> GetByAccountIdAsync(Guid accountId);
}
