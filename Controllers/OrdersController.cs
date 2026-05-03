using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _context;
    private readonly ProductServiceClient _productServiceClient;

    public OrdersController(OrderDbContext context, ProductServiceClient productServiceClient)
    {
        _context = context;
        _productServiceClient = productServiceClient;
    }

    // GET: api/orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        var orders = await _context.Orders.ToListAsync();
        if (!orders.Any())
            return NotFound("No orders found.");
        return orders;
    }

    // GET: api/orders/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
            return NotFound($"Order with ID {id} does not exist.");
        return order;
    }

    // GET: api/orders/user/5
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrdersByUser(int userId)
    {
        var orders = await _context.Orders
            .Where(o => o.UserId == userId)
            .ToListAsync();

        if (!orders.Any())
            return NotFound($"No orders found for user with ID {userId}.");

        return orders;
    }

    // POST: api/orders
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(CreateOrderDto dto)
    {
        // Call Product Service to validate product exists
        ProductResponseDto? product;
        try
        {
            product = await _productServiceClient.GetProductAsync(dto.ProductId);
        }
        catch (Exception)
        {
            return StatusCode(503, "Product Service is currently unavailable. Please try again later.");
        }

        if (product == null)
            return BadRequest($"Product with ID {dto.ProductId} does not exist or is unavailable.");

        if (product.StockQuantity < dto.Quantity)
            return BadRequest($"Insufficient stock. Requested: {dto.Quantity}, Available: {product.StockQuantity}.");

        var order = new Order
        {
            UserId = dto.UserId,
            ProductId = dto.ProductId,
            ProductName = product.Name,
            UnitPrice = product.Price,
            Quantity = dto.Quantity,
            TotalAmount = product.Price * dto.Quantity,
            Status = "Confirmed",
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }
}