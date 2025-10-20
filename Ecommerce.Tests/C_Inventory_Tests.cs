using System;
using Xunit;
using Ecommerce.Domain;
using Moq;

namespace Ecommerce.Tests;

public class C_Inventory_Tests
{
    [Fact]
    public void AddItem_Fails_When_Insufficient_Inventory()
    {
        var cat = Mock.Of<ICatalog>(c => c.GetBySku("SKU1") == new Product("SKU1","Phone",100m));
        var inv = Mock.Of<IInventoryGateway>(i => i.GetAvailable("SKU1") == 3);

        var cart = new CartWithInventory(cat, inv);
        var ex = Assert.Throws<InvalidOperationException>(() => cart.Add("SKU1", 5));
        Assert.Contains("insufficient", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AddItem_Succeeds_When_Enough()
    {
        var cat = Mock.Of<ICatalog>(c => c.GetBySku("SKU1") == new Product("SKU1","Phone",100m));
        var inv = Mock.Of<IInventoryGateway>(i => i.GetAvailable("SKU1") == 10);

        var cart = new CartWithInventory(cat, inv);
        cart.Add("SKU1", 4);
        Assert.Equal(400m, cart.Total());
    }
}
