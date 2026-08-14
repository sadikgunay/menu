namespace Core.Entities;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> Allergens { get; set; } = new();
    public bool IsAvailable { get; set; } = true;

    // Navigation properties
    public Tenant? Tenant { get; set; }
    public Category? Category { get; set; }
}
