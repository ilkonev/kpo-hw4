using MediatR;

namespace OrdersService.Application.Queries;

public record GetOrdersQuery(string UserId) : IRequest<GetOrdersResponse>;
