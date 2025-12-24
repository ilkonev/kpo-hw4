using MediatR;
using Microsoft.Extensions.Logging;
using OrdersService.Application.Commands;
using OrdersService.Application.Repositories;
using OrdersService.Domain;
using Shared.Messages;
using System.Text.Json;

namespace OrdersService.Application.CommandHandlers;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOutboxMessageRepository _outboxRepository;
    private readonly ILogger<CreateOrderCommandHandler> _logger;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IOutboxMessageRepository outboxRepository,
        ILogger<CreateOrderCommandHandler> _logger)
    {
        _orderRepository = orderRepository;
        _outboxRepository = outboxRepository;
        this._logger = _logger;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new Order(request.UserId, request.Description, request.Amount);
        order.MarkPaymentProcessing();

        await _orderRepository.AddAsync(order);

        var paymentRequest = new PaymentRequestMessage
        {
            OrderId = order.Id,
            UserId = order.UserId,
            Amount = order.Amount
        };

        var outboxMessage = new OutboxMessage(
            "PaymentRequest",
            JsonSerializer.Serialize(paymentRequest)
        );

        await _outboxRepository.AddAsync(outboxMessage);

        return order.Id;
    }
}
