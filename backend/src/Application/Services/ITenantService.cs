using Core.DTOs;

namespace Application.Services;

public interface ITenantService
{
    Task<TenantInfoDto?> GetTenantBySlugAsync(string slug);
    Task<TenantInfoDto?> UpdateTenantSettingsAsync(Guid tenantId, UpdateTenantSettingsRequest request);
    Task<bool> UpdatePaymentSettingsAsync(Guid tenantId, UpdateTenantPaymentSettingsRequest request);
    Task<LoginResponseDto> RegisterTenantAsync(RegisterTenantRequestDto request);
    Task<List<TableInfoDto>> GetTenantTablesAsync(Guid tenantId);
    Task<TableInfoDto> CreateTableAsync(Guid tenantId, CreateTableRequest request);
    Task<bool> DeleteTableAsync(Guid tenantId, Guid tableId);
}
