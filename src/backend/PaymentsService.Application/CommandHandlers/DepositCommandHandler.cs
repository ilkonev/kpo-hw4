using MediatR;
using PaymentsService.Application.Commands;
using PaymentsService.Application.Repositories;
using PaymentsService.Domain;

namespace PaymentsService.Application.CommandHandlers;

public class DepositCommandHandler : IRequestHandler<DepositCommand, Unit>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;

    public DepositCommandHandler(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<Unit> Handle(DepositCommand request, CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByUserIdAsync(request.UserId);
        if (account == null)
        {
            throw new InvalidOperationException();
        }

        account.Deposit(request.Amount);

        var transaction = new Transaction(account.Id, TransactionType.Deposit, request.Amount);
        await _transactionRepository.AddAsync(transaction);

        await _accountRepository.UpdateAsync(account);

        return Unit.Value;
    }
}
