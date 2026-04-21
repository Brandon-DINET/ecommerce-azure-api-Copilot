using EcommerceAzure.Application.Orders.Commands.CreateOrder;
using EcommerceAzure.Application.Orders.Queries.GetOrderById;
using EcommerceAzure.Application.Orders.Queries.GetOrdersByUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAzure.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult> CreateOrder(
        [FromBody] CreateOrderCommand command,
        CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(command, ct);

            if (!result.IsSuccess)
                return BadRequest(new { error = result.Error });

            return CreatedAtAction(nameof(GetOrderById), new { id = result.Value }, null);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult> GetOrderById(Guid id, CancellationToken ct)
    {
        try
        {
            var query = new GetOrderByIdQuery(id);
            var result = await _mediator.Send(query, ct);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult> GetOrdersByUserId(Guid userId, CancellationToken ct)
    {
        try
        {
            var query = new GetOrdersByUserIdQuery(userId);
            var result = await _mediator.Send(query, ct);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}