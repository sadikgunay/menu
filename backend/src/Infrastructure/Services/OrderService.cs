using Application.Services;
using Core.DTOs;
using Core.Entities;
using Core.Enums;
using Infrastructure.Data;
using Infrastructure.SignalR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _dbContext;
    private readonly IHubContext<OrderHub> _hubContext;

    public OrderService(AppDbContext dbContext, IHubContext<OrderHub> hubContext)
    {
        _dbContext = dbContext;
        _hubContext = hubContext;
    }

    public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto dto)
    {
        var tenant = await _dbContext.Tenants.FirstOrDefaultAsync(t => t.Slug == dto.TenantSlug);
        if (tenant == null) throw new InvalidOperationException("Tenant not found");

        var table = await _dbContext.Tables.FirstOrDefaultAsync(t => t.TenantId == tenant.Id && t.QrToken == dto.TableToken);
        if (table == null) throw new InvalidOperationException("Table not found");

        var productIds = dto.Items.Select(i => i.ProductId).ToList();
        var products = await _dbContext.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();

        var orderItems = new List<OrderItem>();
        decimal totalAmount = 0;

        foreach (var itemDto in dto.Items)
        {
            var product = products.FirstOrDefault(p => p.Id == itemDto.ProductId);
            if (product == null) continue;

            var unitPrice = product.Price;
            totalAmount += unitPrice * itemDto.Quantity;

            orderItems.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                Quantity = itemDto.Quantity,
                UnitPrice = unitPrice,
                Note = itemDto.Note
            });
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            TableId = table.Id,
            TotalAmount = totalAmount,
            Status = OrderStatus.Pending,
            PaymentStatus = PaymentStatus.Paid, // Mock payment
            OrderType = dto.OrderType,
            CreatedAt = DateTime.UtcNow,
            Notes = dto.Notes,
            Items = orderItems
        };

        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync();

        var responseDto = MapToResponseDto(order, tenant, table, products);

        // SignalR Notification to Kitchen Group
        await _hubContext.Clients.Group($"kitchen-{tenant.Id}").SendAsync("ReceiveNewOrder", responseDto);

        return responseDto;
    }

    public async Task<OrderResponseDto?> GetOrderByIdAsync(Guid orderId)
    {
        var order = await _dbContext.Orders
            .Include(o => o.Tenant)
            .Include(o => o.Table)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null) return null;
        return MapToResponseDto(order, order.Tenant!, order.Table!, order.Items.Select(i => i.Product!).ToList());
    }

    public async Task<List<OrderResponseDto>> GetActiveOrdersForKitchenAsync(Guid tenantId)
    {
        var orders = await _dbContext.Orders
            .Where(o => o.TenantId == tenantId && o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled)
            .OrderByDescending(o => o.CreatedAt)
            .Include(o => o.Tenant)
            .Include(o => o.Table)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .ToListAsync();

        return orders.Select(o => MapToResponseDto(o, o.Tenant!, o.Table!, o.Items.Select(i => i.Product!).ToList())).ToList();
    }

    public async Task<List<OrderResponseDto>> GetTableOrdersAsync(Guid tenantId, Guid tableId)
    {
        var orders = await _dbContext.Orders
            .Where(o => o.TenantId == tenantId && o.TableId == tableId)
            .OrderByDescending(o => o.CreatedAt)
            .Include(o => o.Tenant)
            .Include(o => o.Table)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .ToListAsync();

        return orders.Select(o => MapToResponseDto(o, o.Tenant!, o.Table!, o.Items.Select(i => i.Product!).ToList())).ToList();
    }

    public async Task<OrderResponseDto?> UpdateOrderStatusAsync(Guid tenantId, Guid orderId, OrderStatus status)
    {
        var order = await _dbContext.Orders
            .Include(o => o.Tenant)
            .Include(o => o.Table)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.TenantId == tenantId && o.Id == orderId);

        if (order == null) return null;

        order.Status = status;
        await _dbContext.SaveChangesAsync();

        var responseDto = MapToResponseDto(order, order.Tenant!, order.Table!, order.Items.Select(i => i.Product!).ToList());

        // SignalR Notification to Table Group & Kitchen Group
        await _hubContext.Clients.Group($"table-{tenantId}-{order.TableId}").SendAsync("OrderStatusUpdated", responseDto);
        await _hubContext.Clients.Group($"kitchen-{tenantId}").SendAsync("OrderStatusUpdated", responseDto);

        return responseDto;
    }

    public async Task<DashboardReportDto> GetDashboardReportAsync(Guid tenantId)
    {
        var orders = await _dbContext.Orders
            .Where(o => o.TenantId == tenantId)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .ToListAsync();

        var totalRevenue = orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalAmount);
        var totalOrders = orders.Count;
        var pendingOrders = orders.Count(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Preparing);
        var completedOrders = orders.Count(o => o.Status == OrderStatus.Completed);

        var popularProducts = orders
            .SelectMany(o => o.Items)
            .GroupBy(i => i.Product?.Name ?? "Bilinmeyen Ürün")
            .Select(g => new PopularProductDto
            {
                Name = g.Key,
                TotalQuantity = g.Sum(i => i.Quantity),
                TotalRevenue = g.Sum(i => i.Quantity * i.UnitPrice)
            })
            .OrderByDescending(p => p.TotalQuantity)
            .Take(5)
            .ToList();

        return new DashboardReportDto
        {
            TotalRevenue = totalRevenue,
            TotalOrders = totalOrders,
            PendingOrders = pendingOrders,
            CompletedOrders = completedOrders,
            PopularProducts = popularProducts
        };
    }

    private static OrderResponseDto MapToResponseDto(Order order, Tenant tenant, Table table, List<Product> products)
    {
        return new OrderResponseDto
        {
            Id = order.Id,
            TenantId = order.TenantId,
            TenantName = tenant.Name,
            ServiceType = tenant.ServiceType.ToString(),
            TableId = order.TableId,
            TableNumber = table.TableNumber,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            PaymentStatus = order.PaymentStatus,
            OrderType = order.OrderType,
            CreatedAt = order.CreatedAt,
            Notes = order.Notes,
            Items = order.Items.Select(i =>
            {
                var prod = products.FirstOrDefault(p => p.Id == i.ProductId);
                return new OrderItemResponseDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = prod?.Name ?? "Silinmiş Ürün",
                    ProductImageUrl = prod?.ImageUrl ?? "",
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Note = i.Note
                };
            }).ToList()
        };
    }
}
