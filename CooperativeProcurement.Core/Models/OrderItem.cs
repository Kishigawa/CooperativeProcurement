namespace CooperativeProcurement.Core.Models;

public sealed class OrderItem
{
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => Quantity * UnitPrice;

    public bool IsValid() => !string.IsNullOrWhiteSpace(Name) && Quantity > 0 && UnitPrice >= 0;
}
