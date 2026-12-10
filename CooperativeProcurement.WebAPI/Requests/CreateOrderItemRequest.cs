using System.ComponentModel.DataAnnotations;

namespace CooperativeProcurement.WebAPI.Requests;

/// <summary>
/// Позиция в запросе на создание заказа.
/// </summary>
public sealed record CreateOrderItemRequest
{
    /// <summary>
    /// Наименование товара.
    /// </summary>
    [Required]
    public string? Name { get; init; }

    /// <summary>
    /// Количество.
    /// </summary>
    [Required]
    public int? Quantity { get; init; }

    /// <summary>
    /// Цена за единицу.
    /// </summary>
    [Required]
    public decimal? UnitPrice { get; init; }
}
