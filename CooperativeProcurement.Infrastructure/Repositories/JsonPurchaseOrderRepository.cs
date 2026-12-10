using System.Text.Json;
using System.Text.Json.Serialization;
using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Infrastructure.Repositories;

/// <summary>
/// Репозиторий заказов, хранящий данные в JSON-файле.
/// </summary>
public sealed class JsonPurchaseOrderRepository : IPurchaseOrderRepository, IDisposable
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,

        // Items доступно только для чтения: без Populate позиции теряются при чтении.
        PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate,
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonPurchaseOrderRepository"/> class.
    /// </summary>
    /// <param name="dataDirectory">Каталог для файла данных.</param>
    public JsonPurchaseOrderRepository(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        Directory.CreateDirectory(dataDirectory);
        this._filePath = Path.Combine(dataDirectory, "orders.json");
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await this._lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await this.ReadAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            this._lock.Release();
        }
    }

    /// <inheritdoc/>
    public async Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var orders = await this.GetAllAsync(cancellationToken).ConfigureAwait(false);
        return orders.FirstOrDefault(x => x.Id == id);
    }

    /// <inheritdoc/>
    public Task AddAsync(PurchaseOrder order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);
        return this.ModifyAsync(orders => orders.Add(order), cancellationToken);
    }

    /// <inheritdoc/>
    public Task UpdateAsync(PurchaseOrder order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);
        return this.ModifyAsync(
            orders =>
            {
                var index = orders.FindIndex(x => x.Id == order.Id);
                if (index >= 0)
                {
                    orders[index] = order;
                }
            },
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        this.ModifyAsync(orders => orders.RemoveAll(x => x.Id == id), cancellationToken);

    /// <inheritdoc/>
    public void Dispose() => this._lock.Dispose();

    private async Task ModifyAsync(Action<List<PurchaseOrder>> change, CancellationToken cancellationToken)
    {
        await this._lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var orders = await this.ReadAsync(cancellationToken).ConfigureAwait(false);
            change(orders);

            var stream = File.Create(this._filePath);
            await using (stream.ConfigureAwait(false))
            {
                await JsonSerializer.SerializeAsync(stream, orders, Options, cancellationToken).ConfigureAwait(false);
            }
        }
        finally
        {
            this._lock.Release();
        }
    }

    private async Task<List<PurchaseOrder>> ReadAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(this._filePath))
        {
            return [];
        }

        var stream = File.OpenRead(this._filePath);
        await using (stream.ConfigureAwait(false))
        {
            return await JsonSerializer.DeserializeAsync<List<PurchaseOrder>>(stream, Options, cancellationToken).ConfigureAwait(false) ?? [];
        }
    }
}
