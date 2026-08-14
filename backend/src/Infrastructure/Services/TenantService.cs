using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Services;
using Core.DTOs;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class TenantService : ITenantService
{
    private readonly AppDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public TenantService(AppDbContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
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

    public async Task<LoginResponseDto> RegisterTenantAsync(RegisterTenantRequestDto request)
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

        // Provision default starter tables for QR codes
        var table1 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 1", QrToken = "masa-1", Status = "Available" };
        var table2 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 2", QrToken = "masa-2", Status = "Available" };
        var table3 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 3", QrToken = "masa-3", Status = "Available" };
        _dbContext.Tables.AddRange(table1, table2, table3);

        // Clean / empty menu by default for newly registered cafes!

        await _dbContext.SaveChangesAsync();

        var token = GenerateJwtToken(tenant.Id, tenant.Slug, request.AdminEmail);

        return new LoginResponseDto
        {
            Token = token,
            TenantSlug = tenant.Slug,
            TenantName = tenant.Name
        };
    }

    private string GenerateJwtToken(Guid tenantId, string tenantSlug, string email)
    {
        var secretKey = _configuration["Jwt:SecretKey"] ?? "SUPER_SECRET_JWT_KEY_FOR_QR_MENU_SAAS_PLATFORM_2026";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, email),
            new Claim(ClaimTypes.Email, email),
            new Claim("TenantId", tenantId.ToString()),
            new Claim("TenantSlug", tenantSlug)
        };

        var token = new JwtSecurityToken(
            issuer: "QrMenuApi",
            audience: "QrMenuApp",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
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
