using InventoryOrderApi.Data;
using InventoryOrderApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryOrderApi.Services;

public class OrderService
{
    private readonly AppDbContext _db;
    public OrderService(AppDbContext db) => _db = db;

    /// <summary>Creates an order and decrements stock inside one transaction.</summary>
    public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        var customer = await _db.Customers.FindAsync(request.CustomerId)
            ?? throw new InvalidOperationException("Customer not found.");

        var order = new Order { CustomerId = customer.Id };

        foreach (var item in request.Items)
        {
            var product = await _db.Products.FindAsync(item.ProductId)
                ?? throw new InvalidOperationException($"Product {item.ProductId} not found.");
            if (item.Quantity <= 0)
                throw new InvalidOperationException("Quantity must be positive.");
            if (product.StockQuantity < item.Quantity)
                throw new InvalidOperationException($"Not enough stock for {product.Name}.");

            product.StockQuantity -= item.Quantity;
            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return order;
    }
}
