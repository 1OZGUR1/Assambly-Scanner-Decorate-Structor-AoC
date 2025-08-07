namespace AssamblyHelperApp.Core;

public interface IOrderService : IScopedService
{
    Task<Order> CreateOrderAsync(CreateOrderRequest request);
    Task<Order> GetOrderByIdAsync(int orderId);
    Task<bool> CancelOrderAsync(int orderId);
}