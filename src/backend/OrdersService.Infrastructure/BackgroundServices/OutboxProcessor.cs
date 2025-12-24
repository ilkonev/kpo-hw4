using MassTransit;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrdersService.Application.Repositories;
using OrdersService.Domain;
using Shared.Messages;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace OrdersService.Infrastructure.BackgroundServices;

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
                _logger.LogError(ex, "Ошибка в OutboxProcessor: {Message}", ex.Message);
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
                _logger.LogError(ex, "Ошибка обработки сообщения {MessageId}: {Error}", message.Id, ex.Message);
            }
        }
    }

    private async Task PublishMessageAsync(OutboxMessage message, IBus bus)
    {
        try
        {
            switch (message.Type)
            {
                case "PaymentRequest":
                    if (!string.IsNullOrEmpty(message.Data))
                    {
                        var paymentRequest = JsonSerializer.Deserialize<PaymentRequestMessage>(message.Data);
                        if (paymentRequest != null)
                        {
                            await bus.Publish(paymentRequest);
                        }
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при публикации сообщения типа {MessageType}: {Error}", message.Type, ex.Message);
        }
    }
}
