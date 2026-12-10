using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Infrastructure.Repositories;
using FluentAssertions;

namespace CooperativeProcurement.Tests.Repositories;

public sealed class JsonPurchaseOrderRepositoryTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

    [Fact]
    public async Task AddAsync_ThenReadFromNewInstance_KeepsItems()
    {
        var order = new PurchaseOrder
        {
            SupplierName = "Поставщик",
            Items = { new OrderItem { Name = "Товар", Quantity = 2, UnitPrice = 10m } },
        };
        using (var writer = new JsonPurchaseOrderRepository(this._directory))
        {
            await writer.AddAsync(order);
        }

        using var reader = new JsonPurchaseOrderRepository(this._directory);
        var saved = await reader.GetByIdAsync(order.Id);

        saved.Should().NotBeNull();
        saved!.Items.Should().ContainSingle();
        saved.TotalAmount.Should().Be(20m);
    }

    public void Dispose()
    {
        if (Directory.Exists(this._directory))
        {
            Directory.Delete(this._directory, true);
        }
    }
}
