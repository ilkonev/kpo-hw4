using PaymentsService.Domain;

namespace PaymentsService.Application.Repositories;

public interface IInboxMessageRepository
{
    Task<bool> ExistsAsync(string messageId);
    
    Task AddAsync(InboxMessage message);
}
