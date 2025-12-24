using Microsoft.EntityFrameworkCore;
using PaymentsService.Application.Repositories;
using PaymentsService.Domain;
using PaymentsService.Infrastructure.Persistence;

namespace PaymentsService.Infrastructure.Repositories;

public class InboxMessageRepository : IInboxMessageRepository
{
    private readonly PaymentsDbContext _context;

    public InboxMessageRepository(PaymentsDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(string messageId)
    {
        return await _context.InboxMessages.AnyAsync(m => m.MessageId == messageId);
    }

    public async Task AddAsync(InboxMessage message)
    {
        await _context.InboxMessages.AddAsync(message);
        await _context.SaveChangesAsync();
    }
}
