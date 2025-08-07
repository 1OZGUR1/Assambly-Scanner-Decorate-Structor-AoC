namespace AssamblyHelperApp.Core;

public class CreateOrderRequest
{
    public int UserId { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}