using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Ecommerce.Domain;
using System.Numerics;

namespace Ecommerce.Tests;

public class A_Product_Catalog_Tests
{
    [Fact]
    public void CreateProduct_Valid()
    {
        var p = new Product("SKU1", "Phone", 599.00m);
        Assert.Equal("SKU1", p.Sku);
        Assert.Equal("Phone", p.Name);
        Assert.Equal(599.00m, p.Price);
    }

    [Fact]
    public void CreateProduct_NegativePrice_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Product("SKU2", "Case", -1m));
    }

    [Fact]
    public void Catalog_Add_And_GetBySku()
    {
        var cat = new Catalog();
        cat.Add(new Product("SKU1", "Phone", 599.00m));
        Assert.Equal("Phone", cat.GetBySku("SKU1")!.Name);
    }

    [Fact]
    public void Catalog_MissingSku_ReturnsNull()
    {
        var cat = new Catalog();
        Assert.Null(cat.GetBySku("MISSING"));
    }
}
