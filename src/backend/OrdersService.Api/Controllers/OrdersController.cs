using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrdersService.Application.Commands;
using OrdersService.Application.Queries;

namespace OrdersService.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        [FromHeader(Name = "user-id")] string userId,
        [FromBody] CreateOrderRequest request)
    {
        if (string.IsNullOrEmpty(userId))
            return BadRequest("Требуется User ID");

        if (string.IsNullOrWhiteSpace(request.Description))
            return BadRequest("Требуется описание");

        if (request.Amount <= 0)
            return BadRequest("Сумма должна быть положительной");

        var command = new CreateOrderCommand(userId, request.Description, request.Amount);

        try
        {
            var orderId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetOrder), new { orderId }, new { OrderId = orderId, Message = "Заказ создан, начата обработка платежа" });
        }
        catch (Exception ex)
        {
            return BadRequest($"Ошибка создания заказа: {ex.Message}");
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromHeader(Name = "user-id")] string userId)
    {
        if (string.IsNullOrEmpty(userId))
            return BadRequest();

        var query = new GetOrdersQuery(userId);

        try
        {
            var response = await _mediator.Send(query);
            return Ok(response);
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrder(
        Guid orderId,
        [FromHeader(Name = "user-id")] string userId)
    {
        if (string.IsNullOrEmpty(userId))
            return BadRequest();

        var query = new GetOrderQuery(orderId, userId);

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

public record CreateOrderRequest(string Description, decimal Amount);
