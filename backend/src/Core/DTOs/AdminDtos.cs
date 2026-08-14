using Core.Enums;

namespace Core.DTOs;

public class CreateProductRequest
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> Allergens { get; set; } = new();
    public bool IsAvailable { get; set; } = true;
}

public class UpdateProductRequest : CreateProductRequest
{
}

public class CreateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}

public class CreateTableRequest
{
    public string TableNumber { get; set; } = string.Empty;
}

public class UpdateTenantSettingsRequest
{
    public string Name { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public ServiceType ServiceType { get; set; }
}

public class DashboardReportDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public List<PopularProductDto> PopularProducts { get; set; } = new();
}

public class PopularProductDto
{
    public string Name { get; set; } = string.Empty;
    public int TotalQuantity { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string TenantSlug { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
}
