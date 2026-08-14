using Application.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TenantsController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantsController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetTenantBySlug(string slug)
    {
        var tenant = await _tenantService.GetTenantBySlugAsync(slug);
        if (tenant == null) return NotFound(new { message = "Kafe bulunamadı" });
        return Ok(tenant);
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterTenant([FromBody] RegisterTenantRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.CafeName))
            return BadRequest(new { message = "Kafe adı boş bırakılamaz." });

        var createdTenant = await _tenantService.RegisterTenantAsync(request);
        return CreatedAtAction(nameof(GetTenantBySlug), new { slug = createdTenant.Slug }, createdTenant);
    }

    [HttpPut("{tenantId:guid}/settings")]
    public async Task<IActionResult> UpdateSettings(Guid tenantId, [FromBody] UpdateTenantSettingsRequest request)
    {
        var updated = await _tenantService.UpdateTenantSettingsAsync(tenantId, request);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpPut("{tenantId:guid}/payment-settings")]
    public async Task<IActionResult> UpdatePaymentSettings(Guid tenantId, [FromBody] UpdateTenantPaymentSettingsRequest request)
    {
        var success = await _tenantService.UpdatePaymentSettingsAsync(tenantId, request);
        if (!success) return NotFound();
        return Ok(new { message = "Ödeme ayarları başarıyla güncellendi." });
    }
}
