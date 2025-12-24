using MediatR;
using OrdersService.Application.Queries;
using OrdersService.Application.Repositories;

namespace OrdersService.Application.QueryHandlers;

public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, GetOrdersResponse>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<GetOrdersResponse> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetByUserIdAsync(request.UserId);

        var orderDtos = orders.Select(o => new OrderDto(
            o.Id,
            o.UserId,
            o.Description,
            o.Amount,
            o.Status,
            o.CreatedAt,
            o.UpdatedAt
        ));

        return new GetOrdersResponse(orderDtos);
    }
}
