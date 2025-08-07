using AssamblyHelperApp.Core;
using Microsoft.Extensions.Logging;

namespace AssamblyHelperApp.Services;

public class PaymentService : IPaymentService
{
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(ILogger<PaymentService> logger)
    {
        _logger = logger;
    }

    public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
    {
        _logger.LogInformation("Processing payment for order {OrderId}, amount: {Amount:C}",
            request.OrderId, request.Amount);

        await Task.Delay(200); // Simulate payment processing

        // Simulate payment success/failure
        var isSuccess = request.Amount <= 1000; // Fail for amounts > 1000

        var result = new PaymentResult
        {
            IsSuccess = isSuccess,
            TransactionId = isSuccess ? Guid.NewGuid().ToString() : string.Empty,
            ErrorMessage = isSuccess ? string.Empty : "Payment amount exceeds limit"
        };

        _logger.LogInformation("Payment processing completed for order {OrderId}: {Result}",
            request.OrderId, isSuccess ? "Success" : "Failed");

        return result;
    }
}