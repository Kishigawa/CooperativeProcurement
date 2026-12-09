using System.Text.Json;
using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Infrastructure.Repositories;

public sealed class JsonPurchaseOrderRepository : IPurchaseOrderRepository
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JsonPurchaseOrderRepository(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "orders.json");
    }

    private async Task<List<PurchaseOrder>> ReadAsync(CancellationToken ct)
    {
        if (!File.Exists(_filePath)) return new List<PurchaseOrder>();
        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<PurchaseOrder>>(stream, Options, ct) ?? new();
    }

    private async Task WriteAsync(List<PurchaseOrder> orders, CancellationToken ct)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, orders, Options, ct);
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try { return await ReadAsync(ct); }
        finally { _lock.Release(); }
    }

    public async Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try { return (await ReadAsync(ct)).FirstOrDefault(x => x.Id == id); }
        finally { _lock.Release(); }
    }

    public async Task AddAsync(PurchaseOrder order, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try { var orders = await ReadAsync(ct); orders.Add(order); await WriteAsync(orders, ct); }
        finally { _lock.Release(); }
    }

    public async Task UpdateAsync(PurchaseOrder order, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try { var orders = await ReadAsync(ct); var index = orders.FindIndex(x => x.Id == order.Id); if (index >= 0) { orders[index] = order; await WriteAsync(orders, ct); } }
        finally { _lock.Release(); }
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try { var orders = await ReadAsync(ct); orders.RemoveAll(x => x.Id == id); await WriteAsync(orders, ct); }
        finally { _lock.Release(); }
    }
}
