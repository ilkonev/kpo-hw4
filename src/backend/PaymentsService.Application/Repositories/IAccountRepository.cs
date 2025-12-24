using PaymentsService.Domain;

namespace PaymentsService.Application.Repositories;

public interface IAccountRepository
{
    Task<Account?> GetByUserIdAsync(string userId);
    
    Task<Account?> GetByIdAsync(Guid accountId);
    
    Task AddAsync(Account account);
    
    Task UpdateAsync(Account account);
    
    Task<bool> ExistsByUserIdAsync(string userId);
}
