using Application.Services;
using Core.DTOs;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class TenantService : ITenantService
{
    private readonly AppDbContext _dbContext;

    public TenantService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TenantInfoDto?> GetTenantBySlugAsync(string slug)
    {
        var tenant = await _dbContext.Tenants.FirstOrDefaultAsync(t => t.Slug == slug && t.IsActive);
        if (tenant == null) return null;

        return new TenantInfoDto
        {
            Id = tenant.Id,
            Name = tenant.Name,
            Slug = tenant.Slug,
            LogoUrl = tenant.LogoUrl,
            ServiceType = tenant.ServiceType.ToString()
        };
    }

    public async Task<TenantInfoDto> RegisterTenantAsync(RegisterTenantRequestDto request)
    {
        var slug = !string.IsNullOrWhiteSpace(request.Slug) 
            ? request.Slug.ToLowerInvariant().Replace(" ", "-") 
            : request.CafeName.ToLowerInvariant().Replace(" ", "-");

        var existing = await _dbContext.Tenants.FirstOrDefaultAsync(t => t.Slug == slug);
        if (existing != null)
        {
            slug = $"{slug}-{Guid.NewGuid().ToString()[..4]}";
        }

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = request.CafeName,
            Slug = slug,
            LogoUrl = "https://images.unsplash.com/photo-1554118811-1e0d58224f24?w=200&h=200&fit=crop",
            ServiceType = request.ServiceType,
            PlanType = "FreeTrial",
            SubscriptionExpiresAt = DateTime.UtcNow.AddDays(14),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Tenants.Add(tenant);

        // Provision default starter tables
        var table1 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 1", QrToken = "masa-1", Status = "Available" };
        var table2 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 2", QrToken = "masa-2", Status = "Available" };
        var table3 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 3", QrToken = "masa-3", Status = "Available" };
        _dbContext.Tables.AddRange(table1, table2, table3);

        // Provision starter category
        var defaultCategory = new Category
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = "İçecekler & Kahveler",
            DisplayOrder = 1,
            IsActive = true
        };
        _dbContext.Categories.Add(defaultCategory);

        var starterProduct = new Product
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            CategoryId = defaultCategory.Id,
            Name = "Geleneksel Türk Kahvesi",
            Description = "Bol köpüklü közde Türk kahvesi, lokum eşliğinde.",
            Price = 80.00m,
            ImageUrl = "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?w=600&fit=crop",
            IsAvailable = true
        };
        _dbContext.Products.Add(starterProduct);

        await _dbContext.SaveChangesAsync();

        return new TenantInfoDto
        {
            Id = tenant.Id,
            Name = tenant.Name,
            Slug = tenant.Slug,
            LogoUrl = tenant.LogoUrl,
            ServiceType = tenant.ServiceType.ToString()
        };
    }

    public async Task<TenantInfoDto?> UpdateTenantSettingsAsync(Guid tenantId, UpdateTenantSettingsRequest request)
    {
        var tenant = await _dbContext.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId);
        if (tenant == null) return null;

        tenant.Name = request.Name;
        tenant.LogoUrl = request.LogoUrl;
        tenant.BannerUrl = request.BannerUrl;
        tenant.PrimaryColor = request.PrimaryColor;
        tenant.ServiceType = request.ServiceType;
        tenant.CustomAiPersonaName = request.CustomAiPersonaName;
        tenant.CustomAiGreeting = request.CustomAiGreeting;

        await _dbContext.SaveChangesAsync();

        return new TenantInfoDto
        {
            Id = tenant.Id,
            Name = tenant.Name,
            Slug = tenant.Slug,
            LogoUrl = tenant.LogoUrl,
            ServiceType = tenant.ServiceType.ToString()
        };
    }

    public async Task<bool> UpdatePaymentSettingsAsync(Guid tenantId, UpdateTenantPaymentSettingsRequest request)
    {
        var tenant = await _dbContext.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId);
        if (tenant == null) return false;

        tenant.EnableOnlinePayment = request.EnableOnlinePayment;
        tenant.EnableCashPayment = request.EnableCashPayment;
        tenant.PaymentMerchantId = request.PaymentMerchantId;
        tenant.PaymentApiKey = request.PaymentApiKey;
        tenant.PaymentSecretKey = request.PaymentSecretKey;

        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<List<TableInfoDto>> GetTenantTablesAsync(Guid tenantId)
    {
        var tables = await _dbContext.Tables
            .Where(t => t.TenantId == tenantId)
            .OrderBy(t => t.TableNumber)
            .ToListAsync();

        return tables.Select(t => new TableInfoDto
        {
            Id = t.Id,
            TableNumber = t.TableNumber,
            QrToken = t.QrToken
        }).ToList();
    }

    public async Task<TableInfoDto> CreateTableAsync(Guid tenantId, CreateTableRequest request)
    {
        var slugifiedNumber = request.TableNumber.ToLower().Replace(" ", "-");
        var token = $"{slugifiedNumber}-{Guid.NewGuid().ToString()[..4]}";

        var table = new Core.Entities.Table
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            TableNumber = request.TableNumber,
            QrToken = token,
            Status = "Available"
        };

        _dbContext.Tables.Add(table);
        await _dbContext.SaveChangesAsync();

        return new TableInfoDto
        {
            Id = table.Id,
            TableNumber = table.TableNumber,
            QrToken = table.QrToken
        };
    }

    public async Task<bool> DeleteTableAsync(Guid tenantId, Guid tableId)
    {
        var table = await _dbContext.Tables.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == tableId);
        if (table == null) return false;

        _dbContext.Tables.Remove(table);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
