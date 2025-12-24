using MediatR;
using OrdersService.Application.Queries;
using OrdersService.Application.Repositories;

namespace OrdersService.Application.QueryHandlers;

public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, GetOrderResponse>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<GetOrderResponse> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId);
        if (order == null || order.UserId != request.UserId)
        {
            throw new InvalidOperationException();
        }

        var orderDto = new OrderDto(
            order.Id,
            order.UserId,
            order.Description,
            order.Amount,
            order.Status,
            order.CreatedAt,
            order.UpdatedAt
        );

        return new GetOrderResponse(orderDto);
    }
}
