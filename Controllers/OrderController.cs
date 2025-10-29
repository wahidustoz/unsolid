using Unsolid.Models;
using Unsolid.Services;
using Microsoft.AspNetCore.Mvc;
using Unsolid.Interfaces;

namespace Unsolid.Controllers;

[ApiController]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IDataService _dataService;
    public OrderController(IOrderService OrderService, IDataService dataService)
    {
        _orderService = OrderService;
        _dataService = dataService;
    }

    [HttpGet("orders")]
    public IActionResult GetOrders()
    {
        var orders = _dataService.GetOrders();
        var result = orders.Select(o => new
        {
            o.Id,
            o.CustomerId,
            o.Status,
            o.OrderDate,
            o.Total,
            Items = o.Items.Count
        }).ToList();
        return Ok(result);
    }

    [HttpGet("orders/{id}")]
    public IActionResult GetOrder(int id)
    {
        var order = _dataService.GetOrder(id);
        if (order == null)
        {
            return NotFound(new { error = "Order not found" });
        }
        return Ok(order);
    }

    [HttpPost("orders")]
    public IActionResult CreateOrder([FromBody] Models.OrderCreateRequest request)
    {

        BusinessService.ValidateOrder(request.CustomerId, request.Items, request.ShippingAddress);
        var order = _orderService.CreateOrder(request);

        return Created($"/orders/{order.Id}", order);

    }

    [HttpPost("orders/{id}/ship")]
    public IActionResult ShipOrder(int id)
    {
        var order = _dataService.GetOrder(id);
        if (order == null)
        {
            return NotFound(new { error = "Order not found" });
        }
        if (order.Status != "Pending")
        {
            return BadRequest(new { error = $"Order is already {order.Status}" });
        }

        order.Status = "Shipped";
        order.ShippedDate = DateTime.Now;

        return Ok(new { message = "Order shipped successfully", order });
    }
}

