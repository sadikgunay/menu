using Application.Services;
using Core.DTOs;
using Core.Enums;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var order = await _orderService.CreateOrderAsync(dto);
        return CreatedAtAction(nameof(GetOrderById), new { orderId = order.Id }, order);
    }

    [HttpGet("{orderId:guid}")]
    public async Task<IActionResult> GetOrderById(Guid orderId)
    {
        var order = await _orderService.GetOrderByIdAsync(orderId);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpGet("kitchen/tenant/{tenantId:guid}")]
    public async Task<IActionResult> GetKitchenOrders(Guid tenantId)
    {
        var orders = await _orderService.GetActiveOrdersForKitchenAsync(tenantId);
        return Ok(orders);
    }

    [HttpGet("table/tenant/{tenantId:guid}/table/{tableId:guid}")]
    public async Task<IActionResult> GetTableOrders(Guid tenantId, Guid tableId)
    {
        var orders = await _orderService.GetTableOrdersAsync(tenantId, tableId);
        return Ok(orders);
    }

    [HttpPatch("{orderId:guid}/tenant/{tenantId:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid orderId, Guid tenantId, [FromBody] UpdateOrderStatusDto dto)
    {
        var updated = await _orderService.UpdateOrderStatusAsync(tenantId, orderId, dto.Status);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpGet("reports/tenant/{tenantId:guid}")]
    public async Task<IActionResult> GetReports(Guid tenantId)
    {
        var report = await _orderService.GetDashboardReportAsync(tenantId);
        return Ok(report);
    }
}
