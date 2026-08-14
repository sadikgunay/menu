using API.Middlewares;
using Application.AI;
using Application.Services;
using Core.Interfaces;
using Infrastructure.Data;
using Infrastructure.Payment;
using Infrastructure.Services;
using Infrastructure.SignalR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add Services
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS policy for Next.js frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "https://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Configure DbContext (PostgreSQL with EF Core InMemory fallback)
var useInMemory = builder.Configuration.GetValue<bool>("UseInMemoryDatabase", true);
var postgresConn = builder.Configuration.GetConnectionString("PostgreSQL");

if (!useInMemory && !string.IsNullOrEmpty(postgresConn))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(postgresConn));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase("QrMenuInMemoryDb"));
}

// SignalR Service
builder.Services.AddSignalR();

// HTTP Client
builder.Services.AddHttpClient();

// Business & Application Services Registration (Infrastructure implementations)
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPaymentService, MockPayTRPaymentService>();

// AI Strategy Services
builder.Services.AddTransient<GeminiChatService>();
builder.Services.AddTransient<SelfHostedOllamaChatService>();
builder.Services.AddScoped<IChatbotStrategyResolver, ChatbotStrategyResolver>();

// JWT Authentication
var jwtSecret = builder.Configuration["Jwt:SecretKey"] ?? "SUPER_SECRET_JWT_KEY_FOR_QR_MENU_SAAS_PLATFORM_2026";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "QrMenuApi",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "QrMenuApp",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
    });

var app = builder.Build();

// Middleware Pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Map SignalR Hub
app.MapHub<OrderHub>("/hubs/order");

// Seed Database
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DataSeeder.SeedAsync(dbContext);
}

app.Run();
