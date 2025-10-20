using System;
using Xunit;
using Ecommerce.Domain;

namespace Ecommerce.Tests;

public class B_Cart_Tests
{
    private sealed class FakeCatalog : ICatalog
    {
        private readonly Dictionary<string, Product> _p = new();
        public FakeCatalog(IEnumerable<Product> p) { foreach (var x in p) _p[x.Sku] = x; }
        public Product? GetBySku(string sku) => _p.TryGetValue(sku, out var v) ? v : null;
    }

    [Fact]
    public void AddItem_Ok_TotalWorks()
    {
        var cat = new FakeCatalog(new[] { new Product("SKU1","Phone",600m) });
        var cart = new Cart(cat);
        cart.Add("SKU1", 2);
        Assert.Equal(1200m, cart.Total());
    }

    [Fact]
    public void AddItem_MissingProduct_Throws()
    {
        var cart = new Cart(new FakeCatalog(Array.Empty<Product>()));
        Assert.Throws<ArgumentException>(() => cart.Add("NOPE", 1));
    }

    [Fact]
    public void AddItem_QtyMustBePositiveInt()
    {
        var cart = new Cart(new FakeCatalog(new[] { new Product("A","A",10m) }));
        Assert.Throws<ArgumentException>(() => cart.Add("A", 0));
        Assert.Throws<ArgumentException>(() => cart.Add("A", -1));
    }

    [Fact]
    public void Remove_RemovesItem()
    {
        var cart = new Cart(new FakeCatalog(new[] { new Product("A","A",10m) }));
        cart.Add("A", 1);
        cart.Remove("A");
        Assert.Equal(0m, cart.Total());
    }
}
