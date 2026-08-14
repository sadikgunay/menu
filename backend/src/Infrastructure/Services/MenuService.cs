using Application.Services;
using Core.DTOs;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class MenuService : IMenuService
{
    private readonly AppDbContext _dbContext;

    public MenuService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PublicMenuDto?> GetPublicMenuAsync(string tenantSlug, string tableToken)
    {
        var tenant = await _dbContext.Tenants.FirstOrDefaultAsync(t => t.Slug == tenantSlug && t.IsActive);
        if (tenant == null) return null;

        var table = await _dbContext.Tables.FirstOrDefaultAsync(t => t.TenantId == tenant.Id && t.QrToken == tableToken);
        if (table == null) return null;

        var categories = await _dbContext.Categories
            .Where(c => c.TenantId == tenant.Id && c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .Include(c => c.Products)
            .ToListAsync();

        return new PublicMenuDto
        {
            Tenant = new TenantInfoDto
            {
                Id = tenant.Id,
                Name = tenant.Name,
                Slug = tenant.Slug,
                LogoUrl = tenant.LogoUrl,
                ServiceType = tenant.ServiceType.ToString()
            },
            Table = new TableInfoDto
            {
                Id = table.Id,
                TableNumber = table.TableNumber,
                QrToken = table.QrToken
            },
            Categories = categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                DisplayOrder = c.DisplayOrder,
                Products = c.Products.Select(p => new ProductDto
                {
                    Id = p.Id,
                    CategoryId = p.CategoryId,
                    CategoryName = c.Name,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    Allergens = p.Allergens,
                    IsAvailable = p.IsAvailable
                }).ToList()
            }).ToList()
        };
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync(Guid tenantId)
    {
        var categories = await _dbContext.Categories
            .Where(c => c.TenantId == tenantId)
            .OrderBy(c => c.DisplayOrder)
            .Include(c => c.Products)
            .ToListAsync();

        return categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            DisplayOrder = c.DisplayOrder,
            Products = c.Products.Select(p => new ProductDto
            {
                Id = p.Id,
                CategoryId = p.CategoryId,
                CategoryName = c.Name,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                Allergens = p.Allergens,
                IsAvailable = p.IsAvailable
            }).ToList()
        }).ToList();
    }

    public async Task<CategoryDto> CreateCategoryAsync(Guid tenantId, CreateCategoryRequest request)
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = request.Name,
            DisplayOrder = request.DisplayOrder,
            IsActive = true
        };

        _dbContext.Categories.Add(category);
        await _dbContext.SaveChangesAsync();

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            DisplayOrder = category.DisplayOrder,
            Products = new List<ProductDto>()
        };
    }

    public async Task<bool> DeleteCategoryAsync(Guid tenantId, Guid categoryId)
    {
        var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId);
        if (category == null) return false;

        _dbContext.Categories.Remove(category);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<ProductDto> CreateProductAsync(Guid tenantId, CreateProductRequest request)
    {
        var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == request.CategoryId);
        if (category == null) throw new InvalidOperationException("Category not found");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            CategoryId = request.CategoryId,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            ImageUrl = request.ImageUrl,
            Allergens = request.Allergens ?? new List<string>(),
            IsAvailable = request.IsAvailable
        };

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();

        return new ProductDto
        {
            Id = product.Id,
            CategoryId = product.CategoryId,
            CategoryName = category.Name,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl,
            Allergens = product.Allergens,
            IsAvailable = product.IsAvailable
        };
    }

    public async Task<ProductDto?> UpdateProductAsync(Guid tenantId, Guid productId, UpdateProductRequest request)
    {
        var product = await _dbContext.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == productId);

        if (product == null) return null;

        product.CategoryId = request.CategoryId;
        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.ImageUrl = request.ImageUrl;
        product.Allergens = request.Allergens;
        product.IsAvailable = request.IsAvailable;

        await _dbContext.SaveChangesAsync();

        return new ProductDto
        {
            Id = product.Id,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? "",
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl,
            Allergens = product.Allergens,
            IsAvailable = product.IsAvailable
        };
    }

    public async Task<bool> ToggleProductAvailabilityAsync(Guid tenantId, Guid productId)
    {
        var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == productId);
        if (product == null) return false;

        product.IsAvailable = !product.IsAvailable;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProductAsync(Guid tenantId, Guid productId)
    {
        var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == productId);
        if (product == null) return false;

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
