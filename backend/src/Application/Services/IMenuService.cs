using Core.DTOs;

namespace Application.Services;

public interface IMenuService
{
    Task<PublicMenuDto?> GetPublicMenuAsync(string tenantSlug, string tableToken);
    Task<List<CategoryDto>> GetCategoriesAsync(Guid tenantId);
    Task<CategoryDto> CreateCategoryAsync(Guid tenantId, CreateCategoryRequest request);
    Task<bool> DeleteCategoryAsync(Guid tenantId, Guid categoryId);
    Task<ProductDto> CreateProductAsync(Guid tenantId, CreateProductRequest request);
    Task<ProductDto?> UpdateProductAsync(Guid tenantId, Guid productId, UpdateProductRequest request);
    Task<bool> ToggleProductAvailabilityAsync(Guid tenantId, Guid productId);
    Task<bool> DeleteProductAsync(Guid tenantId, Guid productId);
}
