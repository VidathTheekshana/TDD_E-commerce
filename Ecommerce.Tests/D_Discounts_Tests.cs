using System;
using Xunit;
using Ecommerce.Domain;
using Moq;

namespace Ecommerce.Tests;

public class D_Discounts_Tests
{
    [Fact]
    public void Bulk_Discount_Line_10Percent_When_Qty_AtLeast_10()
    {
        var cat = Mock.Of<ICatalog>(c => c.GetBySku("X") == new Product("X","X",10m));
        var cart = new Cart(cat);
        cart.Add("X", 10); // 100

        var engine = new DiscountEngine(new IDiscountRule[]
        {
            new BulkQuantityRule(minQty:10, percent:0.10m)
        });

        var totals = engine.Apply(cart.Items, cart.Total());
        Assert.Equal(100m, totals.Subtotal);
        Assert.Equal(10m, totals.DiscountTotal);
        Assert.Equal(90m, totals.FinalTotal);
    }

    [Fact]
    public void Order_Discount_5Percent_When_Subtotal_AtLeast_1000()
    {
        var cat = Mock.Of<ICatalog>(c => c.GetBySku("A") == new Product("A","A",600m));
        var cart = new Cart(cat);
        cart.Add("A", 2); // 1200

        var engine = new DiscountEngine(new IDiscountRule[]
        {
            new OrderTotalRule(threshold:1000m, percent:0.05m)
        });

        var totals = engine.Apply(cart.Items, cart.Total());
        Assert.Equal(1200m, totals.Subtotal);
        Assert.Equal(60m, totals.DiscountTotal);
        Assert.Equal(1140m, totals.FinalTotal);
    }
}
