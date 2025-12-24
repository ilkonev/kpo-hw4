using OrdersService.Domain;

namespace OrdersService.Application.Queries;

public record OrderDto(
    Guid Id,
    string? UserId,
    string? Description,
    decimal Amount,
    OrderStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
