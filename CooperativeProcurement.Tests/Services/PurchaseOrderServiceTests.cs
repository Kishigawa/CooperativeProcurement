using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Services;
using FluentAssertions;
using Moq;

namespace CooperativeProcurement.Tests.Services;

public sealed class PurchaseOrderServiceTests
{
    private readonly Mock<IPurchaseOrderRepository> _repositoryMock = new();
    private readonly PurchaseOrderService _service;

    public PurchaseOrderServiceTests()
    {
        _service = new PurchaseOrderService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidOrder_SetsDefaultsAndSaves()
    {
        var order = ValidOrder();
        var result = await _service.CreateAsync(order);

        result.Should().BeSameAs(order);
        result.Id.Should().NotBe(Guid.Empty);
        result.OrderDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        result.Status.Should().Be(OrderStatus.Draft);
        _repositoryMock.Verify(r => r.AddAsync(order, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_NullOrder_ThrowsArgumentNullException()
    {
        Func<Task> act = () => _service.CreateAsync(null!);
        await act.Should().ThrowAsync<ArgumentNullException>();
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<PurchaseOrder>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_InvalidSupplier_ThrowsArgumentException(string supplier)
    {
        var order = ValidOrder();
        order.SupplierName = supplier;
        Func<Task> act = () => _service.CreateAsync(order);
        await act.Should().ThrowAsync<ArgumentException>();
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<PurchaseOrder>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_EmptyItems_ThrowsArgumentException()
    {
        var order = ValidOrder();
        order.Items.Clear();
        Func<Task> act = () => _service.CreateAsync(order);
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task ChangeStatusAsync_ExistingOrder_UpdatesStatus()
    {
        var order = ValidOrder();
        _repositoryMock.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        var result = await _service.ChangeStatusAsync(order.Id, OrderStatus.Submitted);

        result.Should().BeTrue();
        order.Status.Should().Be(OrderStatus.Submitted);
        _repositoryMock.Verify(r => r.UpdateAsync(order, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ChangeStatusAsync_MissingOrder_ReturnsFalse()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((PurchaseOrder?)null);
        var result = await _service.ChangeStatusAsync(Guid.NewGuid(), OrderStatus.Submitted);
        result.Should().BeFalse();
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<PurchaseOrder>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingOrder_DeletesIt()
    {
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(ValidOrder());
        var result = await _service.DeleteAsync(id);
        result.Should().BeTrue();
        _repositoryMock.Verify(r => r.DeleteAsync(id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetTotalAsync_SumsOrderTotals()
    {
        var orders = new[] { ValidOrder(), ValidOrder() };
        _repositoryMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(orders);
        var total = await _service.GetTotalAsync();
        total.Should().Be(40m);
    }

    private static PurchaseOrder ValidOrder() => new()
    {
        SupplierName = "ООО Ромашка",
        Items = { new OrderItem { Name = "Товар", Quantity = 2, UnitPrice = 10m } }
    };
}
