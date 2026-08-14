using Core.Interfaces;

namespace Infrastructure.Payment;

public class MockPayTRPaymentService : IPaymentService
{
    public Task<PaymentResult> ProcessPaymentAsync(Guid orderId, decimal amount, string currency = "TRY")
    {
        // Mock successful payment processing
        return Task.FromResult(new PaymentResult
        {
            Success = true,
            TransactionId = $"PAYTR-MOCK-{Guid.NewGuid().ToString()[..8].ToUpper()}",
            ErrorMessage = string.Empty
        });
    }
}
