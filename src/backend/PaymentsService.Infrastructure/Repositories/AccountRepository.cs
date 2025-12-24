using Microsoft.EntityFrameworkCore;
using PaymentsService.Application.Repositories;
using PaymentsService.Domain;
using PaymentsService.Infrastructure.Persistence;

namespace PaymentsService.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly PaymentsDbContext _context;

    public AccountRepository(PaymentsDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetByUserIdAsync(string userId)
    {
        return await _context.Accounts.FirstOrDefaultAsync(a => a.UserId == userId);
    }

    public async Task<Account?> GetByIdAsync(Guid accountId)
    {
        return await _context.Accounts.FindAsync(accountId);
    }

    public async Task AddAsync(Account account)
    {
        await _context.Accounts.AddAsync(account);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Account account)
    {
        _context.Accounts.Update(account);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByUserIdAsync(string userId)
    {
        return await _context.Accounts.AnyAsync(a => a.UserId == userId);
    }
}
