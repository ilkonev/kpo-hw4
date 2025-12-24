using MediatR;

namespace PaymentsService.Application.Commands;

public record DepositCommand(string UserId, decimal Amount) : IRequest<Unit>;
