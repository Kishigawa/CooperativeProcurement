using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Services;
using CooperativeProcurement.WebAPI.Requests;
using Microsoft.AspNetCore.Mvc;

namespace CooperativeProcurement.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PurchaseOrdersController(PurchaseOrderService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await service.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var order = await service.GetByIdAsync(id, ct);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var order = new PurchaseOrder { SupplierName = request.SupplierName, Items = request.Items.Select(x => new OrderItem { Name = x.Name, Quantity = x.Quantity, UnitPrice = x.UnitPrice }).ToList() };
        try { await service.CreateAsync(order, ct); }
        catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateStatusRequest request, CancellationToken ct) =>
        await service.ChangeStatusAsync(id, request.Status, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) ? NoContent() : NotFound();

    [HttpGet("total")]
    public async Task<IActionResult> GetTotal(CancellationToken ct) => Ok(new { total = await service.GetTotalAsync(ct) });
}
