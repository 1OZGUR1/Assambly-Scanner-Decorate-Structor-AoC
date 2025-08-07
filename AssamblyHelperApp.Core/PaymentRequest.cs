namespace AssamblyHelperApp.Core;

public class PaymentRequest
{
    public decimal Amount { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public int OrderId { get; set; }
}