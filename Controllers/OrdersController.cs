using InventoryOrderApi.Data;
using InventoryOrderApi.Models;
using InventoryOrderApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryOrderApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly OrderService _orders;
    public OrdersController(AppDbContext db, OrderService orders)
    {
        _db = db; _orders = orders;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Orders.Include(o => o.Customer).Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest request)
    {
        try
        {
            var order = await _orders.CreateOrderAsync(request);
            return CreatedAtAction(nameof(GetAll), new { id = order.Id },
                new { order.Id, order.CustomerId, order.CreatedAt, order.Status, order.Total });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("sales-summary")]
    public async Task<IActionResult> SalesSummary()
    {
        var summary = await _db.OrderItems
            .GroupBy(i => i.Product!.Name)
            .Select(g => new
            {
                Product = g.Key,
                UnitsSold = g.Sum(i => i.Quantity),
                Revenue = g.Sum(i => i.Quantity * i.UnitPrice)
            })
            .OrderByDescending(s => s.Revenue)
            .ToListAsync();
        return Ok(summary);
    }
}
