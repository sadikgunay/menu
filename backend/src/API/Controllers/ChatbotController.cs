using Application.AI;
using Application.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatbotController : ControllerBase
{
    private readonly IChatbotStrategyResolver _strategyResolver;
    private readonly IMenuService _menuService;

    public ChatbotController(IChatbotStrategyResolver strategyResolver, IMenuService menuService)
    {
        _strategyResolver = strategyResolver;
        _menuService = menuService;
    }

    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] ChatRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.TenantSlug))
        {
            return BadRequest(new { message = "Tenant slug gereklidir." });
        }

        // Get public menu for context (using 'default' or first available table token if not provided)
        var menu = await _menuService.GetPublicMenuAsync(request.TenantSlug, "masa-1");
        if (menu == null)
        {
            return NotFound(new { message = "Kafe menüsü bulunamadı." });
        }

        var strategy = _strategyResolver.GetStrategy();
        var response = await strategy.GenerateResponseAsync(request, menu);
        return Ok(response);
    }
}
