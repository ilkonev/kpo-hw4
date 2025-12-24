using MassTransit;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PaymentsService.Application.Repositories;
using PaymentsService.Domain;
using Shared.Messages;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace PaymentsService.Infrastructure.BackgroundServices;

public class OutboxProcessor : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxProcessor> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(10);

    public OutboxProcessor(IServiceProvider serviceProvider, ILogger<OutboxProcessor> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxMessagesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }

    private async Task ProcessOutboxMessagesAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var outboxRepository = scope.ServiceProvider.GetRequiredService<IOutboxMessageRepository>();
        var bus = scope.ServiceProvider.GetRequiredService<IBus>();

        var messages = await outboxRepository.GetUnprocessedAsync();

        foreach (var message in messages)
        {
            try
            {
                await PublishMessageAsync(message, bus);
                await outboxRepository.MarkAsProcessedAsync(message.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка отправки сообщения {MessageId}: {Error}", message.Id, ex.Message);
            }
        }
    }

    private async Task PublishMessageAsync(OutboxMessage message, IBus bus)
    {
                switch (message.Type)
                {
                    case "PaymentCompleted":
                        if (!string.IsNullOrEmpty(message.Data))
                        {
                            var paymentCompleted = JsonSerializer.Deserialize<PaymentCompletedMessage>(message.Data);
                            if (paymentCompleted != null)
                            {
                                await bus.Publish(paymentCompleted);
                            }
                        }
                        break;
                    case "PaymentFailed":
                        if (!string.IsNullOrEmpty(message.Data))
                        {
                            var paymentFailed = JsonSerializer.Deserialize<PaymentFailedMessage>(message.Data);
                            if (paymentFailed != null)
                            {
                                await bus.Publish(paymentFailed);
                            }
                        }
                        break;
                    default:
                        _logger.LogWarning("Неизвестный тип сообщения: {0}", message.Type);
                        break;
                }
    }
}
