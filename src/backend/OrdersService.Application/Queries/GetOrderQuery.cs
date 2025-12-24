using MediatR;

namespace OrdersService.Application.Queries;

public record GetOrderQuery(Guid OrderId, string UserId) : IRequest<GetOrderResponse>;
