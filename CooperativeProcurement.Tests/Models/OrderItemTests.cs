using CooperativeProcurement.Core.Models;
using FluentAssertions;

namespace CooperativeProcurement.Tests.Models;

public sealed class OrderItemTests
{
    [Fact]
    public void TotalPrice_MultipliesQuantityAndPrice()
    {
        new OrderItem { Name = "Товар", Quantity = 3, UnitPrice = 12.5m }.TotalPrice.Should().Be(37.5m);
    }

    [Fact]
    public void IsValid_ValidItem_ReturnsTrue()
    {
        new OrderItem { Name = "Товар", Quantity = 1, UnitPrice = 0m }.IsValid().Should().BeTrue();
    }

    [Fact]
    public void IsValid_NegativePrice_ReturnsFalse()
    {
        new OrderItem { Name = "Товар", Quantity = 1, UnitPrice = -1m }.IsValid().Should().BeFalse();
    }
}
