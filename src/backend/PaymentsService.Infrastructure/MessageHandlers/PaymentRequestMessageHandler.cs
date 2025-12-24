using MassTransit;
using Microsoft.Extensions.Logging;
using PaymentsService.Application.Repositories;
using PaymentsService.Domain;
using Shared.Messages;
using System.Text.Json;

namespace PaymentsService.Infrastructure.MessageHandlers;

public class PaymentRequestMessageHandler : IConsumer<PaymentRequestMessage>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IInboxMessageRepository _inboxRepository;
    private readonly IOutboxMessageRepository _outboxRepository;
    private readonly ILogger<PaymentRequestMessageHandler> _logger;

    public PaymentRequestMessageHandler(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        IInboxMessageRepository inboxRepository,
        IOutboxMessageRepository outboxRepository,
        ILogger<PaymentRequestMessageHandler> logger)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _inboxRepository = inboxRepository;
        _outboxRepository = outboxRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentRequestMessage> context)
    {
        var message = context.Message;
        var messageId = context.MessageId?.ToString();

        if (string.IsNullOrEmpty(messageId))
        {
            _logger.LogWarning("Получено сообщение без идентификатора");
            return;
        }

        if (await _inboxRepository.ExistsAsync(messageId))
        {
            _logger.LogInformation("Сообщение {0} уже обработано", messageId);
            return;
        }
        var inboxMessage = new InboxMessage(messageId, "PaymentRequest", JsonSerializer.Serialize(message));
        await _inboxRepository.AddAsync(inboxMessage);

        try
        {
            await ProcessPaymentAsync(message);
            _logger.LogInformation("Завершена обработка платежа для заказа {0}", message.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обработки платежа для заказа {OrderId}: {Error}",
                message.OrderId, ex.Message);
            throw;
        }
    }

    private async Task ProcessPaymentAsync(PaymentRequestMessage message)
    {
        if (string.IsNullOrEmpty(message.UserId))
        {
            _logger.LogWarning("Получен запрос платежа без UserId");
            await PublishPaymentFailedAsync(message, "UserId не указан");
            return;
        }

        _logger.LogInformation("Проверка аккаунта для пользователя {0}", message.UserId);

        var account = await _accountRepository.GetByUserIdAsync(message.UserId);
        if (account == null)
        {
            _logger.LogWarning("Аккаунт для пользователя {0} не найден", message.UserId);
            await PublishPaymentFailedAsync(message, "Аккаунт не найден");
            return;
        }

        _logger.LogInformation("Проверка баланса: доступно {0}, требуется {1}", account.Balance, message.Amount);

        if (!account.CanWithdraw(message.Amount))
        {
            _logger.LogWarning("Недостаточно средств для пользователя {0}", message.UserId);
            await PublishPaymentFailedAsync(message, "Недостаточно средств");
            return;
        }

        _logger.LogInformation("Выполнение платежа для заказа {0}", message.OrderId);

        account.Withdraw(message.Amount);

        var transaction = new Transaction(account.Id, TransactionType.Withdrawal, message.Amount, message.OrderId);
        await _transactionRepository.AddAsync(transaction);

        await _accountRepository.UpdateAsync(account);

        _logger.LogInformation("Платеж выполнен успешно, отправка подтверждения");
        await PublishPaymentCompletedAsync(message);
    }

    private async Task PublishPaymentCompletedAsync(PaymentRequestMessage message)
    {
        var paymentCompleted = new PaymentCompletedMessage
        {
            OrderId = message.OrderId,
            UserId = message.UserId,
            Amount = message.Amount,
            ProcessedAt = DateTime.UtcNow
        };

        var outboxMessage = new OutboxMessage(
            "PaymentCompleted",
            JsonSerializer.Serialize(paymentCompleted)
        );

        await _outboxRepository.AddAsync(outboxMessage);
    }

    private async Task PublishPaymentFailedAsync(PaymentRequestMessage message, string reason)
    {
        var paymentFailed = new PaymentFailedMessage
        {
            OrderId = message.OrderId,
            UserId = message.UserId,
            Amount = message.Amount,
            Reason = reason,
            ProcessedAt = DateTime.UtcNow
        };

        var outboxMessage = new OutboxMessage(
            "PaymentFailed",
            JsonSerializer.Serialize(paymentFailed)
        );

        await _outboxRepository.AddAsync(outboxMessage);
    }
}
