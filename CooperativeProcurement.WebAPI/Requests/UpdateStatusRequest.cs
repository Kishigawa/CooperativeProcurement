using System.ComponentModel.DataAnnotations;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.WebAPI.Requests;

/// <summary>
/// Запрос на изменение статуса заказа.
/// </summary>
public sealed record UpdateStatusRequest
{
    /// <summary>
    /// Новый статус.
    /// </summary>
    [Required]
    [EnumDataType(typeof(OrderStatus))]
    public OrderStatus? Status { get; init; }
}
