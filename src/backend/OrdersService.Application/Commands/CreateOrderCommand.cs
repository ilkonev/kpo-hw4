using MediatR;

namespace OrdersService.Application.Commands;

public record CreateOrderCommand(string UserId, string Description, decimal Amount) : IRequest<Guid>;
