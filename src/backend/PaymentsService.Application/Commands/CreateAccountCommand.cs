using MediatR;

namespace PaymentsService.Application.Commands;

public record CreateAccountCommand(string UserId) : IRequest<Unit>;
