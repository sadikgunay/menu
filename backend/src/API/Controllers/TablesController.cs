using Application.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TablesController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TablesController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    [HttpGet("tenant/{tenantId:guid}")]
    public async Task<IActionResult> GetTables(Guid tenantId)
    {
        var tables = await _tenantService.GetTenantTablesAsync(tenantId);
        return Ok(tables);
    }

    [HttpPost("tenant/{tenantId:guid}")]
    public async Task<IActionResult> CreateTable(Guid tenantId, [FromBody] CreateTableRequest request)
    {
        var table = await _tenantService.CreateTableAsync(tenantId, request);
        return Ok(table);
    }

    [HttpDelete("{tableId:guid}/tenant/{tenantId:guid}")]
    public async Task<IActionResult> DeleteTable(Guid tableId, Guid tenantId)
    {
        var result = await _tenantService.DeleteTableAsync(tenantId, tableId);
        if (!result) return NotFound();
        return NoContent();
    }
}
