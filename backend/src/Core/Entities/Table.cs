namespace Core.Entities;

public class Table
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public string QrToken { get; set; } = string.Empty;
    public string Status { get; set; } = "Available"; // Available, Occupied, Reserved

    // Navigation properties
    public Tenant? Tenant { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
