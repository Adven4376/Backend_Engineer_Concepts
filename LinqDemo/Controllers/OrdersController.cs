using IdempotencyDemo.Models;
using IdempotencyDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdempotencyDemo.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orders;

    public OrdersController(OrderService orders)
    {
        _orders = orders;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrder command,
        CancellationToken cancellationToken)
    {
        var key = Request.Headers["Idempotency-Key"].ToString();

        if (string.IsNullOrWhiteSpace(key))
        {
            return BadRequest(new { error = "The Idempotency-Key header is required." });
        }

        var result = await _orders.CreateAsync(key, command, cancellationToken);

        if (result.IsConflict)
        {
            return Conflict(new { error = result.Error });
        }

        return StatusCode(result.Response!.StatusCode, result.Response.Body);
    }
}
