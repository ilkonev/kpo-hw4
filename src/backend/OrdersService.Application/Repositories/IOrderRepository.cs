using OrdersService.Domain;

namespace OrdersService.Application.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid orderId);
    
    Task<IEnumerable<Order>> GetByUserIdAsync(string userId);
    
    Task AddAsync(Order order);
    
    Task UpdateAsync(Order order);
}
