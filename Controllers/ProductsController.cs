using InventoryOrderApi.Data;
using InventoryOrderApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryOrderApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Products.OrderBy(p => p.Name).ToListAsync());

    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock([FromQuery] int threshold = 10) =>
        Ok(await _db.Products.Where(p => p.StockQuantity <= threshold)
            .OrderBy(p => p.StockQuantity).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(ProductRequest request)
    {
        var product = new Product
        {
            Sku = request.Sku, Name = request.Name,
            Price = request.Price, StockQuantity = request.StockQuantity
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product);
    }
}
