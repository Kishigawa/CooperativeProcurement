namespace CooperativeProcurement.Core.Models;

/// <summary>
/// Позиция заказа на закупку.
/// </summary>
public sealed class OrderItem
{
    /// <summary>
    /// Наименование товара.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Количество единиц товара.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Цена одной единицы товара.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Общая стоимость позиции.
    /// </summary>
    public decimal TotalPrice => Quantity * UnitPrice;

    /// <summary>
    /// Проверяет корректность данных позиции.
    /// </summary>
    /// <returns>true, если данные корректны; иначе false.</returns>
    public bool IsValid() =>
        !string.IsNullOrWhiteSpace(Name) &&
        Quantity > 0 &&
        UnitPrice >= 0;
}
