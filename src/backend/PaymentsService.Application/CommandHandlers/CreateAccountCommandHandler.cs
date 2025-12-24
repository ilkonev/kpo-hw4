using MediatR;
using PaymentsService.Application.Commands;
using PaymentsService.Application.Repositories;
using PaymentsService.Domain;

namespace PaymentsService.Application.CommandHandlers;

public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, Unit>
{
    private readonly IAccountRepository _accountRepository;

    public CreateAccountCommandHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<Unit> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var existingAccount = await _accountRepository.GetByUserIdAsync(request.UserId);
        if (existingAccount != null)
        {
            throw new InvalidOperationException("Аккаунт уже существует");
        }

        var account = new Account(request.UserId);
        await _accountRepository.AddAsync(account);

        return Unit.Value;
    }
}
