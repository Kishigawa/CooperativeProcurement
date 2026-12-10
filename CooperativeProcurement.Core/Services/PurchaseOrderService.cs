using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Core.Services;

/// <summary>
/// Сервис для управления заказами на закупку.
/// </summary>
/// <param name="repository">Репозиторий заказов.</param>
public sealed class PurchaseOrderService(IPurchaseOrderRepository repository)
{
    /// <summary>
    /// Получает список всех заказов.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Список заказов.</returns>
    public Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken ct = default) =>
        repository.GetAllAsync(ct);

    /// <summary>
    /// Получает заказ по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Найденный заказ или null.</returns>
    public Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        repository.GetByIdAsync(id, ct);

    /// <summary>
    /// Создаёт новый заказ.
    /// </summary>
    /// <param name="order">Создаваемый заказ.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Созданный заказ.</returns>
    /// <exception cref="ArgumentNullException">Если заказ не задан.</exception>
    /// <exception cref="ArgumentException">Если данные заказа некорректны.</exception>
    public async Task<PurchaseOrder> CreateAsync(PurchaseOrder order, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (!order.IsValid())
        {
            throw new ArgumentException("Заказ содержит некорректные данные.", nameof(order));
        }

        order.Id = Guid.NewGuid();
        order.OrderDate = DateTime.UtcNow;
        order.Status = OrderStatus.Draft;

        await repository.AddAsync(order, ct).ConfigureAwait(false);

        return order;
    }

    /// <summary>
    /// Изменяет статус заказа.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="status">Новый статус заказа.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>true, если статус изменён; иначе false.</returns>
    public async Task<bool> ChangeStatusAsync(Guid id, OrderStatus status, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(id, ct).ConfigureAwait(false);

        if (order is null || !Enum.IsDefined(status))
        {
            return false;
        }

        order.Status = status;

        await repository.UpdateAsync(order, ct).ConfigureAwait(false);

        return true;
    }

    /// <summary>
    /// Удаляет заказ.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>true, если заказ удалён; иначе false.</returns>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        if (await repository.GetByIdAsync(id, ct).ConfigureAwait(false) is null)
        {
            return false;
        }

        await repository.DeleteAsync(id, ct).ConfigureAwait(false);

        return true;
    }

    /// <summary>
    /// Вычисляет общую стоимость всех заказов.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Общая сумма заказов.</returns>
    public async Task<decimal> GetTotalAsync(CancellationToken ct = default)
    {
        var orders = await repository.GetAllAsync(ct).ConfigureAwait(false);

        return orders.Sum(order => order.TotalAmount);
    }
}
