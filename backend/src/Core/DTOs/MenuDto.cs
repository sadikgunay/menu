namespace Core.DTOs;

public class PublicMenuDto
{
    public TenantInfoDto Tenant { get; set; } = new();
    public TableInfoDto Table { get; set; } = new();
    public List<CategoryDto> Categories { get; set; } = new();
}

public class TenantInfoDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string ServiceType { get; set; } = "SelfService";
}

public class TableInfoDto
{
    public Guid Id { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public string QrToken { get; set; } = string.Empty;
}

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public List<ProductDto> Products { get; set; } = new();
}

public class ProductDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> Allergens { get; set; } = new();
    public bool IsAvailable { get; set; } = true;
}
