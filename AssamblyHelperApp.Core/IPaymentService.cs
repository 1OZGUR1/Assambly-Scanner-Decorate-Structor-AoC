namespace AssamblyHelperApp.Core;

public interface IPaymentService : IScopedService
{
    Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request);
}