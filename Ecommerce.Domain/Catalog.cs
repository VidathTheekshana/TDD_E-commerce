namespace Ecommerce.Domain;

public sealed class Catalog
{
    private readonly Dictionary<string, Product> _bySku = new();

    public void Add(Product p) => _bySku[p.Sku] = p;

    public Product? GetBySku(string sku) => _bySku.TryGetValue(sku, out var p) ? p : null;
}
