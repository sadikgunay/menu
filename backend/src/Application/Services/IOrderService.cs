using Core.DTOs;
using Core.Enums;

namespace Application.Services;

public interface IOrderService
{
    Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto dto);
    Task<OrderResponseDto?> GetOrderByIdAsync(Guid orderId);
    Task<List<OrderResponseDto>> GetActiveOrdersForKitchenAsync(Guid tenantId);
    Task<List<OrderResponseDto>> GetTableOrdersAsync(Guid tenantId, Guid tableId);
    Task<OrderResponseDto?> UpdateOrderStatusAsync(Guid tenantId, Guid orderId, OrderStatus status);
    Task<DashboardReportDto> GetDashboardReportAsync(Guid tenantId);
}
