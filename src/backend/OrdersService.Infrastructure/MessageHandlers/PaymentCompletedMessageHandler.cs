using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Messages;
using OrdersService.Application.Repositories;

namespace OrdersService.Infrastructure.MessageHandlers;

public class PaymentCompletedMessageHandler : IConsumer<PaymentCompletedMessage>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<PaymentCompletedMessageHandler> _logger;

    public PaymentCompletedMessageHandler(
        IOrderRepository orderRepository,
        ILogger<PaymentCompletedMessageHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentCompletedMessage> context)
    {
        var message = context.Message;
        var order = await _orderRepository.GetByIdAsync(message.OrderId);
        if (order == null)
        {
            _logger.LogError("Заказ {0} не найден в базе данных", message.OrderId);
            return;
        }

        if (order.UserId != message.UserId)
        {
            _logger.LogWarning("Несоответствие UserId: заказ {0}, сообщение {1}",
                order.UserId, message.UserId);
            return;
        }

        _logger.LogInformation("Текущий статус заказа {0}: {1}", order.Id, order.Status);

        try
        {
            order.MarkPaymentCompleted();
            await _orderRepository.UpdateAsync(order);

            _logger.LogInformation("Статус заказа {0} изменен на PaymentCompleted", message.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении статуса заказа {OrderId}: {Error}",
                message.OrderId, ex.Message);
            throw;
        }
    }
}
