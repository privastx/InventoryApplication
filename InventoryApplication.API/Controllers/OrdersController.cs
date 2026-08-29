using InventoryApplication.Core.Models;
using InventoryApplication.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApplication.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetAll()
    {
        var orders = await _service.GetOrdersAsync();
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetById(int id)
    {
        var order = await _service.GetOrderByIdAsync(id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<List<Sale>>> GetDetails(int id)
    {
        var details = await _service.GetOrderDetailsAsync(id);
        return Ok(details);
    }

    [HttpPost]
    public async Task<ActionResult<Order>> Create([FromBody] Order order)
    {
        var created = await _service.CreateOrderAsync(order);
        return CreatedAtAction(nameof(GetById), new { id = created.OrderID }, created);
    }
}