using CooperativeProcurement.Core.Models;
using FluentAssertions;

namespace CooperativeProcurement.Tests.Models;

public sealed class PurchaseOrderTests
{
    [Fact]
    public void TotalAmount_MultipleItems_ReturnsSum()
    {
        var order = new PurchaseOrder
        {
            Items =
            [
                new OrderItem { Name = "Молоко", Quantity = 10, UnitPrice = 85.50m },
                new OrderItem { Name = "Хлеб", Quantity = 20, UnitPrice = 45m },
                new OrderItem { Name = "Сыр", Quantity = 5, UnitPrice = 350m }
            ]
        };
        order.TotalAmount.Should().Be(3505m);
    }

    [Fact]
    public void TotalAmount_EmptyItems_ReturnsZero()
    {
        new PurchaseOrder().TotalAmount.Should().Be(0m);
    }

    [Fact]
    public void IsValid_ValidOrder_ReturnsTrue()
    {
        var order = new PurchaseOrder
        {
            SupplierName = "ООО Ромашка",
            Items = [new OrderItem { Name = "Молоко", Quantity = 1, UnitPrice = 50m }]
        };
        order.IsValid().Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void IsValid_EmptySupplier_ReturnsFalse(string supplier)
    {
        var order = new PurchaseOrder
        {
            SupplierName = supplier,
            Items = [new OrderItem { Name = "Молоко", Quantity = 1, UnitPrice = 50m }]
        };
        order.IsValid().Should().BeFalse();
    }

    [Fact]
    public void IsValid_EmptyItems_ReturnsFalse()
    {
        new PurchaseOrder { SupplierName = "Поставщик" }.IsValid().Should().BeFalse();
    }

    [Fact]
    public void IsValid_InvalidItem_ReturnsFalse()
    {
        var order = new PurchaseOrder
        {
            SupplierName = "Поставщик",
            Items = [new OrderItem { Name = "Товар", Quantity = -1, UnitPrice = 10m }]
        };
        order.IsValid().Should().BeFalse();
    }
}
