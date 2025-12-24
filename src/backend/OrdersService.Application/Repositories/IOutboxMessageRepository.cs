using OrdersService.Domain;

namespace OrdersService.Application.Repositories;

public interface IOutboxMessageRepository
{
    Task AddAsync(OutboxMessage message);
    
    Task<IEnumerable<OutboxMessage>> GetUnprocessedAsync(int batchSize = 50);
    
    Task MarkAsProcessedAsync(Guid messageId);
}
