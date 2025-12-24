using MediatR;

namespace PaymentsService.Application.Queries;

public record GetBalanceQuery(string UserId) : IRequest<GetBalanceResponse>;
