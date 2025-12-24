using OrdersService.Application.Queries;

namespace OrdersService.Application.Queries;

public record GetOrdersResponse(IEnumerable<OrderDto> Orders);
