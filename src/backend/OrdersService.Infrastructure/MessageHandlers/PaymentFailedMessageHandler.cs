using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Messages;
using OrdersService.Application.Repositories;

namespace OrdersService.Infrastructure.MessageHandlers;

public class PaymentFailedMessageHandler : IConsumer<PaymentFailedMessage>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<PaymentFailedMessageHandler> _logger;

    public PaymentFailedMessageHandler(
        IOrderRepository orderRepository,
        ILogger<PaymentFailedMessageHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentFailedMessage> context)
    {
        var message = context.Message;
        var order = await _orderRepository.GetByIdAsync(message.OrderId);
        if (order == null)
        {
            _logger.LogWarning("Заказ {0} не найден", message.OrderId);
            return;
        }

        if (order.UserId != message.UserId)
        {
            _logger.LogWarning("Заказ {0} не найден", message.OrderId);
            return;
        }

        try
        {
            order.MarkPaymentFailed();
            await _orderRepository.UpdateAsync(order);

            _logger.LogInformation("Платеж для заказа {0} отклонен", message.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message, message.OrderId);
            throw;
        }
    }
}
