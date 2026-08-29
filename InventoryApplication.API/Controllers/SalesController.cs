using InventoryApplication.Core.Models;
using InventoryApplication.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApplication.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly ISalesService _service;

    public SalesController(ISalesService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Sale>>> GetAll()
    {
        var sales = await _service.GetSalesAsync();
        return Ok(sales);
    }

    [HttpGet("order/{orderId}")]
    public async Task<ActionResult<List<Sale>>> GetByOrderId(int orderId)
    {
        var sales = await _service.GetSalesByOrderIdAsync(orderId);
        return Ok(sales);
    }

    [HttpGet("product/{productName}")]
    public async Task<ActionResult<List<Sale>>> GetByProduct(string productName)
    {
        var sales = await _service.GetSalesByProductAsync(productName);
        return Ok(sales);
    }

    [HttpGet("history")]
    public async Task<ActionResult<List<Sale>>> GetHistory([FromQuery] int productId, [FromQuery] int days = 30)
    {
        var sales = await _service.GetSalesHistoryAsync(productId, days);
        return Ok(sales);
    }

    [HttpPost]
    public async Task<IActionResult> CreateFromOrder([FromBody] CreateSalesFromOrderRequest request)
    {
        await _service.CreateSalesFromOrderAsync(request.OrderId, request.Sales);
        return Ok();
    }

    [HttpPost("update-quantity")]
    public async Task<IActionResult> UpdateQuantity([FromBody] UpdateQuantityRequest request)
    {
        await _service.UpdateProductQuantityAsync(request.ProductId, request.Quantity);
        return Ok();
    }
}

public record CreateSalesFromOrderRequest(int OrderId, List<Sale> Sales);
public record UpdateQuantityRequest(int ProductId, int Quantity);