using InventoryApplication.Core.Models;
using InventoryApplication.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApplication.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Customer>>> GetAll()
    {
        var customers = await _service.GetCustomersAsync();
        return Ok(customers);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<Customer>>> Search([FromQuery] string q)
    {
        var customers = await _service.GetCustomersByNameAsync(q);
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Customer>> GetById(int id)
    {
        var customer = await _service.GetCustomerByIdAsync(id);
        if (customer == null) return NotFound();
        return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> Create([FromBody] Customer customer)
    {
        var created = await _service.CreateCustomerAsync(customer);
        return CreatedAtAction(nameof(GetById), new { id = created.CustomerID }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Customer>> Update(int id, [FromBody] Customer customer)
    {
        if (id != customer.CustomerID) return BadRequest();
        var updated = await _service.UpdateCustomerAsync(customer);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteCustomerAsync(id);
        return NoContent();
    }
}