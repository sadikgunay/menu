using Core.Enums;

namespace Core.Entities;

public class Tenant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string BannerUrl { get; set; } = string.Empty;
    public string PrimaryColor { get; set; } = "#f59e0b"; // Default Amber-500
    public ServiceType ServiceType { get; set; } = ServiceType.SelfService;
    
    // Custom AI Waiter Persona
    public string CustomAiPersonaName { get; set; } = "AI Garson Asistan";
    public string CustomAiGreeting { get; set; } = "Hoş geldiniz! Bugün size ne ikram etmemi istersiniz?";

    // Custom Tenant Payment Gateway Credentials (PayTR / POS)
    public bool EnableOnlinePayment { get; set; } = true;
    public bool EnableCashPayment { get; set; } = true;
    public string PaymentMerchantId { get; set; } = string.Empty;
    public string PaymentApiKey { get; set; } = string.Empty;
    public string PaymentSecretKey { get; set; } = string.Empty;

    // SaaS Plan & Lifecycle
    public string PlanType { get; set; } = "FreeTrial"; // FreeTrial, ProMonthly, Enterprise
    public DateTime SubscriptionExpiresAt { get; set; } = DateTime.UtcNow.AddDays(14);
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Table> Tables { get; set; } = new List<Table>();
    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
