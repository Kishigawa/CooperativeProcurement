using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Services;
using CooperativeProcurement.WebAPI.Requests;
using Microsoft.AspNetCore.Mvc;

namespace CooperativeProcurement.WebAPI.Controllers;

/// <summary>
/// API заказов на закупку.
/// </summary>
/// <param name="service">Сервис заказов.</param>
[ApiController]
[Route("api/[controller]")]
public sealed class PurchaseOrdersController(PurchaseOrderService service) : ControllerBase
{
    /// <summary>
    /// Получает все заказы.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Список заказов.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        this.Ok(await service.GetAllAsync(ct).ConfigureAwait(false));

    /// <summary>
    /// Получает заказ по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Заказ или 404.</returns>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var order = await service.GetByIdAsync(id, ct).ConfigureAwait(false);
        return order is null ? this.NotFound() : this.Ok(order);
    }

    /// <summary>
    /// Создаёт заказ.
    /// </summary>
    /// <param name="request">Данные заказа.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Созданный заказ или 400.</returns>
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var order = new PurchaseOrder { SupplierName = request.SupplierName ?? string.Empty };
        foreach (var item in request.Items ?? [])
        {
            if (item is null)
            {
                return this.BadRequest(new { error = "Позиция заказа не может быть null." });
            }

            order.Items.Add(new OrderItem
            {
                Name = item.Name ?? string.Empty,
                Quantity = item.Quantity.GetValueOrDefault(),
                UnitPrice = item.UnitPrice.GetValueOrDefault(),
            });
        }

        try
        {
            await service.CreateAsync(order, ct).ConfigureAwait(false);
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(new { error = ex.Message });
        }

        return this.CreatedAtAction(nameof(this.GetById), new { id = order.Id }, order);
    }

    /// <summary>
    /// Изменяет статус заказа.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="request">Новый статус.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>204, 400 или 404.</returns>
    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateStatusRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var changed = await service.ChangeStatusAsync(id, request.Status.GetValueOrDefault(), ct).ConfigureAwait(false);
        return changed ? this.NoContent() : this.NotFound();
    }

    /// <summary>
    /// Удаляет заказ.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>204 или 404.</returns>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct).ConfigureAwait(false) ? this.NoContent() : this.NotFound();

    /// <summary>
    /// Получает общую сумму всех заказов.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Общая сумма.</returns>
    [HttpGet("total")]
    public async Task<IActionResult> GetTotal(CancellationToken ct) =>
        this.Ok(new { total = await service.GetTotalAsync(ct).ConfigureAwait(false) });
}
