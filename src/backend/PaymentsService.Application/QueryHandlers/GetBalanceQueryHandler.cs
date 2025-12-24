using MediatR;
using PaymentsService.Application.Queries;
using PaymentsService.Application.Repositories;

namespace PaymentsService.Application.QueryHandlers;

public class GetBalanceQueryHandler : IRequestHandler<GetBalanceQuery, GetBalanceResponse>
{
    private readonly IAccountRepository _accountRepository;

    public GetBalanceQueryHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<GetBalanceResponse> Handle(GetBalanceQuery request, CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByUserIdAsync(request.UserId);
        if (account == null)
        {
            throw new InvalidOperationException();
        }

        return new GetBalanceResponse(account.Balance);
    }
}
