using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Core.Services;

public sealed class PurchaseOrderService(IPurchaseOrderRepository repository)
{
    public Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken ct = default) => repository.GetAllAsync(ct);
    public Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken ct = default) => repository.GetByIdAsync(id, ct);

    public async Task<PurchaseOrder> CreateAsync(PurchaseOrder order, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!order.IsValid()) throw new ArgumentException("Заказ содержит некорректные данные.", nameof(order));
        order.Id = Guid.NewGuid();
        order.OrderDate = DateTime.UtcNow;
        order.Status = OrderStatus.Draft;
        await repository.AddAsync(order, ct);
        return order;
    }

    public async Task<bool> ChangeStatusAsync(Guid id, OrderStatus status, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(id, ct);
        if (order is null || !Enum.IsDefined(status)) return false;
        order.Status = status;
        await repository.UpdateAsync(order, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        if (await repository.GetByIdAsync(id, ct) is null) return false;
        await repository.DeleteAsync(id, ct);
        return true;
    }

    public async Task<decimal> GetTotalAsync(CancellationToken ct = default) =>
        (await repository.GetAllAsync(ct)).Sum(order => order.TotalAmount);
}
