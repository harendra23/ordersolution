using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderApi.Data;
using OrderApi.Models;

namespace OrderApi.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _context;

    public OrdersController(
        OrderDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetOrders()
    {
        return Ok(
            _context.Orders
                .OrderByDescending(x => x.CreatedDate).ToList());
    }

    [HttpPost]
    public IActionResult CreateOrder(
        Order order)
    {
        order.Id = Guid.NewGuid();
        order.Status = "New";
        order.CreatedDate =
            DateTime.UtcNow;
        order.ModifiedDate = null;

        _context.Orders.Add(order);
        _context.SaveChanges();

        return Ok(order);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateOrder(
        Guid id,
        [FromBody] UpdateOrderRequest request)
    {
        if (request == null || request.Quantity <= 0)
        {
            return BadRequest("Quantity must be greater than 0.");
        }

        var order =
            _context.Orders.FirstOrDefault(x => x.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        if (!string.Equals(order.Status, "New", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Only orders with status 'New' can be modified.");
        }

        order.Quantity = request.Quantity;
        order.ModifiedDate = DateTime.UtcNow;

        _context.SaveChanges();

        return Ok(order);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteOrder(Guid id)
    {
        var order =
            _context.Orders.FirstOrDefault(x => x.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        _context.Orders.Remove(order);

        _context.SaveChanges();

        return NoContent();
    }
}
