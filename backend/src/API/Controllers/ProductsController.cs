using Application.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMenuService _menuService;

    public ProductsController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    [HttpPost("tenant/{tenantId:guid}")]
    public async Task<IActionResult> CreateProduct(Guid tenantId, [FromBody] CreateProductRequest request)
    {
        var product = await _menuService.CreateProductAsync(tenantId, request);
        return Ok(product);
    }

    [HttpPut("{productId:guid}/tenant/{tenantId:guid}")]
    public async Task<IActionResult> UpdateProduct(Guid productId, Guid tenantId, [FromBody] UpdateProductRequest request)
    {
        var product = await _menuService.UpdateProductAsync(tenantId, productId, request);
        if (product == null) return NotFound();
        return Ok(product);
    }

    [HttpPatch("{productId:guid}/tenant/{tenantId:guid}/toggle-availability")]
    public async Task<IActionResult> ToggleAvailability(Guid productId, Guid tenantId)
    {
        var success = await _menuService.ToggleProductAvailabilityAsync(tenantId, productId);
        if (!success) return NotFound();
        return Ok(new { success = true });
    }

    [HttpDelete("{productId:guid}/tenant/{tenantId:guid}")]
    public async Task<IActionResult> DeleteProduct(Guid productId, Guid tenantId)
    {
        var success = await _menuService.DeleteProductAsync(tenantId, productId);
        if (!success) return NotFound();
        return NoContent();
    }
}
