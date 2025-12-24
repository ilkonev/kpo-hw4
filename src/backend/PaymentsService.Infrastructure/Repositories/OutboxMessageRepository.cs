using Microsoft.EntityFrameworkCore;
using PaymentsService.Application.Repositories;
using PaymentsService.Domain;
using PaymentsService.Infrastructure.Persistence;

namespace PaymentsService.Infrastructure.Repositories;

public class OutboxMessageRepository : IOutboxMessageRepository
{
    private readonly PaymentsDbContext _context;

    public OutboxMessageRepository(PaymentsDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(OutboxMessage message)
    {
        await _context.OutboxMessages.AddAsync(message);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<OutboxMessage>> GetUnprocessedAsync(int batchSize = 50)
    {
        return await _context.OutboxMessages
            .Where(m => m.ProcessedAt == null)
            .OrderBy(m => m.CreatedAt)
            .Take(batchSize)
            .ToListAsync();
    }

    public async Task MarkAsProcessedAsync(Guid messageId)
    {
        var message = await _context.OutboxMessages.FindAsync(messageId);
        if (message != null)
        {
            message.MarkAsProcessed();
            await _context.SaveChangesAsync();
        }
    }
}
