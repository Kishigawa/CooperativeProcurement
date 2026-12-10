using System.Collections.ObjectModel;

namespace CooperativeProcurement.Core.Models;

/// <summary>
/// Заказ на закупку товаров.
/// </summary>
public sealed class PurchaseOrder
{
    /// <summary>
    /// Уникальный идентификатор заказа.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Наименование поставщика.
    /// </summary>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>
    /// Дата создания заказа.
    /// </summary>
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Список позиций заказа.
    /// </summary>
    public Collection<OrderItem> Items { get; } = new Collection<OrderItem>();

    /// <summary>
    /// Общая стоимость заказа.
    /// </summary>
    public decimal TotalAmount => Items.Sum(item => item.TotalPrice);

    /// <summary>
    /// Текущий статус заказа.
    /// </summary>
    public OrderStatus Status { get; set; } = OrderStatus.Draft;

    /// <summary>
    /// Проверяет корректность данных заказа.
    /// </summary>
    /// <returns>true, если заказ корректен; иначе false.</returns>
    public bool IsValid() =>
        !string.IsNullOrWhiteSpace(SupplierName) &&
        Items.Count > 0 &&
        Items.All(item => item.IsValid());
}
