using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Services;
using Core.DTOs;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var tenant = await _dbContext.Tenants.FirstOrDefaultAsync(t => t.Slug == "lezzet-duragi" && t.IsActive);
        if (tenant == null) return null;

        if (request.Email == "admin@lezzetduragi.com" && request.Password == "Admin123!")
        {
            var token = GenerateJwtToken(tenant.Id, tenant.Slug, request.Email);
            return new LoginResponseDto
            {
                Token = token,
                TenantSlug = tenant.Slug,
                TenantName = tenant.Name
            };
        }

        return null;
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
}
