using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Core.Interfaces;

/// <summary>
/// Репозиторий для работы с заказами на закупку.
/// </summary>
public interface IPurchaseOrderRepository
{
    /// <summary>
    /// Получает все заказы.
    /// </summary>
    Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает заказ по идентификатору.
    /// </summary>
    Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавляет новый заказ.
    /// </summary>
    Task AddAsync(PurchaseOrder order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет существующий заказ.
    /// </summary>
    Task UpdateAsync(PurchaseOrder order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет заказ по идентификатору.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
