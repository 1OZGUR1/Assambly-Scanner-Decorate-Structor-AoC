using AssamblyHelperApp.Core;
using Microsoft.Extensions.Logging;

namespace AssamblyHelperApp.Services;

public class OrderService : IOrderService, ICacheableService
{
    private readonly ILogger<OrderService> _logger;
    private readonly IPaymentService _paymentService;
    private readonly IEmailService _emailService;
    private static readonly List<Order> _orders = new();
    private static int _orderIdCounter = 1;

    public string CacheKey => "OrderService";

    public OrderService(
        ILogger<OrderService> logger,
        IPaymentService paymentService,
        IEmailService emailService)
    {
        _logger = logger;
        _paymentService = paymentService;
        _emailService = emailService;
    }

    public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
    {
        _logger.LogInformation("Creating order for user {UserId}", request.UserId);

        var order = new Order
        {
            Id = _orderIdCounter++,
            UserId = request.UserId,
            Items = request.Items,
            Amount = request.Items.Sum(x => x.Price * x.Quantity),
            Status = "Created",
            CreatedAt = DateTime.UtcNow
        };

        _orders.Add(order);

        // Process payment
        var paymentRequest = new PaymentRequest
        {
            Amount = order.Amount,
            OrderId = order.Id,
            CardNumber = "1234-5678-9012-3456"
        };

        var paymentResult = await _paymentService.ProcessPaymentAsync(paymentRequest);

        if (paymentResult.IsSuccess)
        {
            order.Status = "Paid";
            await _emailService.SendEmailAsync("user@example.com", "Order Confirmation",
                $"Your order {order.Id} has been confirmed.");
        }
        else
        {
            order.Status = "PaymentFailed";
        }

        _logger.LogInformation("Order {OrderId} created with status {Status}", order.Id, order.Status);
        return order;
    }

    public async Task<Order> GetOrderByIdAsync(int orderId)
    {
        _logger.LogInformation("Retrieving order {OrderId}", orderId);
        await Task.Delay(50); // Simulate database access

        var order = _orders.FirstOrDefault(x => x.Id == orderId);
        if (order == null)
        {
            _logger.LogWarning("Order {OrderId} not found", orderId);
        }

        return order!;
    }

    public async Task<bool> CancelOrderAsync(int orderId)
    {
        _logger.LogInformation("Cancelling order {OrderId}", orderId);
        await Task.Delay(50);

        var order = _orders.FirstOrDefault(x => x.Id == orderId);
        if (order != null && order.Status != "Cancelled")
        {
            order.Status = "Cancelled";
            _logger.LogInformation("Order {OrderId} cancelled successfully", orderId);
            return true;
        }

        _logger.LogWarning("Failed to cancel order {OrderId}", orderId);
        return false;
    }
}