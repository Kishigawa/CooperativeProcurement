namespace CooperativeProcurement.WebAPI.Requests;

public sealed record CreateOrderRequest(string SupplierName, List<CreateOrderItemRequest> Items);
public sealed record CreateOrderItemRequest(string Name, int Quantity, decimal UnitPrice);
