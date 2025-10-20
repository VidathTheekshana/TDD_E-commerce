using System;
using Xunit;
using Ecommerce.Domain;
using Moq;

namespace Ecommerce.Tests;

public class F_Orders_Tests
{
    [Fact]
    public void Successful_Checkout_Creates_Order_In_Repo()
    {
        var cat = Mock.Of<ICatalog>(c => c.GetBySku("A") == new Product("A","A",100m));
        var inv = Mock.Of<IInventoryGateway>(i => i.GetAvailable("A") == 10);
        var cart = new Cart(cat); cart.Add("A", 3); // 300
        var discounts = new DiscountEngine(Array.Empty<IDiscountRule>());

        var pay = Mock.Of<IPaymentGateway>();
        var repo = new InMemoryOrdersRepository();

        var svc = new CheckoutWithOrders(inv, discounts, pay, repo);
        var res = svc.Checkout(cart.Items, cart.Total(), "tok_ok");

        Assert.True(res.Success);
        Assert.Single(repo.Saved);
        Assert.Equal(300m, repo.Saved[0].Total);
        Assert.Single(repo.Saved[0].Items);
        Assert.Equal("A", repo.Saved[0].Items[0].Sku);
    }
}
