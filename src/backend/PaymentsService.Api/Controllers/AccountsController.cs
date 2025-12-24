using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentsService.Application.Commands;
using PaymentsService.Application.Queries;

namespace PaymentsService.Api.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AccountsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromHeader(Name = "user-id")] string userId)
    {
        if (string.IsNullOrEmpty(userId))
            return BadRequest();

        var command = new CreateAccountCommand(userId);

        try
        {
            await _mediator.Send(command);
            return Ok();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit(
        [FromHeader(Name = "user-id")] string userId,
        [FromBody] DepositRequest request)
    {
        if (string.IsNullOrEmpty(userId))
            return BadRequest();

        if (request.Amount <= 0)
            return BadRequest();

        var command = new DepositCommand(userId, request.Amount);

        try
        {
            await _mediator.Send(command);
            return Ok();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance([FromHeader(Name = "user-id")] string userId)
    {
        if (string.IsNullOrEmpty(userId))
            return BadRequest();

        var query = new GetBalanceQuery(userId);

        try
        {
            var response = await _mediator.Send(query);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}

public record DepositRequest(decimal Amount);
