using System.ComponentModel.DataAnnotations;

namespace CooperativeProcurement.WebAPI.Requests;

/// <summary>
/// Запрос на создание заказа.
/// </summary>
public sealed record CreateOrderRequest
{
    /// <summary>
    /// Наименование поставщика.
    /// </summary>
    [Required]
    public string? SupplierName { get; init; }

    /// <summary>
    /// Позиции заказа.
    /// </summary>
    [Required]
    public IReadOnlyList<CreateOrderItemRequest>? Items { get; init; }
}
