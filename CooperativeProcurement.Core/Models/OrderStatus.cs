namespace CooperativeProcurement.Core.Models;

/// <summary>
/// Статусы заказа на закупку.
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// Черновик заказа.
    /// </summary>
    Draft = 0,

    /// <summary>
    /// Заказ отправлен.
    /// </summary>
    Submitted = 1,

    /// <summary>
    /// Заказ получен.
    /// </summary>
    Received = 2,
}
