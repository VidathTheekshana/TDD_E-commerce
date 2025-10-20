using System;
using Xunit;
using Ecommerce.Domain;
using Moq;

namespace Ecommerce.Tests;

public class E_Checkout_Tests
{
    [Fact]
    public void Checkout_Success_Charges_Final_Total()
    {
        var cat = Mock.Of<ICatalog>(c => c.GetBySku("A") == new Product("A","A",600m));
        var inv = Mock.Of<IInventoryGateway>(i => i.GetAvailable("A") == 10);
        var cart = new Cart(cat); cart.Add("A", 2); // 1200

        var engine = new DiscountEngine(new IDiscountRule[] { new OrderTotalRule(1000m, 0.05m) }); // -60 = 1140

        var pay = new Mock<IPaymentGateway>();
        var svc = new CheckoutService(inv, engine, pay.Object);

        var res = svc.Checkout(cart.Items, cart.Total(), "tok_123");

        Assert.True(res.Success);
        Assert.Equal(1140m, res.AmountCharged);
        pay.Verify(p => p.Charge(1140m, "tok_123"), Times.Once);
    }

    [Fact]
    public void Checkout_Failure_DoesNotCreateOrder_ReturnsError()
    {
        var cat = Mock.Of<ICatalog>(c => c.GetBySku("B") == new Product("B","B",50m));
        var inv = Mock.Of<IInventoryGateway>(i => i.GetAvailable("B") == 5);
        var cart = new Cart(cat); cart.Add("B", 1);

        var engine = new DiscountEngine(Array.Empty<IDiscountRule>());

        var pay = new Mock<IPaymentGateway>();
        pay.Setup(p => p.Charge(It.IsAny<decimal>(), It.IsAny<string>()))
           .Throws(new InvalidOperationException("Payment declined"));

        var svc = new CheckoutService(inv, engine, pay.Object);
        var res = svc.Checkout(cart.Items, cart.Total(), "tok_fail");

        Assert.False(res.Success);
        Assert.Contains("payment", res.Error!, StringComparison.OrdinalIgnoreCase);
    }
}
