using Application.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IMenuService _menuService;

    public CategoriesController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    [HttpGet("public/{tenantSlug}/{tableToken}")]
    public async Task<IActionResult> GetPublicMenu(string tenantSlug, string tableToken)
    {
        var menu = await _menuService.GetPublicMenuAsync(tenantSlug, tableToken);
        if (menu == null) return NotFound(new { message = "Geçersiz Kafe veya Masa QR kodu!" });
        return Ok(menu);
    }

    [HttpGet("tenant/{tenantId:guid}")]
    public async Task<IActionResult> GetTenantCategories(Guid tenantId)
    {
        var categories = await _menuService.GetCategoriesAsync(tenantId);
        return Ok(categories);
    }

    [HttpPost("tenant/{tenantId:guid}")]
    public async Task<IActionResult> CreateCategory(Guid tenantId, [FromBody] CreateCategoryRequest request)
    {
        var category = await _menuService.CreateCategoryAsync(tenantId, request);
        return Ok(category);
    }

    [HttpDelete("{categoryId:guid}/tenant/{tenantId:guid}")]
    public async Task<IActionResult> DeleteCategory(Guid categoryId, Guid tenantId)
    {
        var result = await _menuService.DeleteCategoryAsync(tenantId, categoryId);
        if (!result) return NotFound();
        return NoContent();
    }
}
