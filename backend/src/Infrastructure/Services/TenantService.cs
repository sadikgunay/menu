using Application.Services;
using Core.DTOs;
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

    public async Task<TenantInfoDto?> UpdateTenantSettingsAsync(Guid tenantId, UpdateTenantSettingsRequest request)
    {
        var tenant = await _dbContext.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId);
        if (tenant == null) return null;

        tenant.Name = request.Name;
        tenant.LogoUrl = request.LogoUrl;
        tenant.ServiceType = request.ServiceType;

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
