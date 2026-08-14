using Core.Enums;

namespace Core.Entities;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid TableId { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public OrderType OrderType { get; set; } = OrderType.DineIn;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    // Navigation properties
    public Tenant? Tenant { get; set; }
    public Table? Table { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
