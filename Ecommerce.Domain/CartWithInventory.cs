namespace Ecommerce.Domain;

public sealed class CartWithInventory
{
    private readonly ICatalog _catalog;
    private readonly IInventoryGateway _inventory;
    private readonly Dictionary<string, LineItem> _items = new();

    public CartWithInventory(ICatalog catalog, IInventoryGateway inventory)
    {
        _catalog = catalog; _inventory = inventory;
    }

    public void Add(string sku, int qty)
    {
        if (qty <= 0) throw new ArgumentException("Quantity must be > 0");
        var p = _catalog.GetBySku(sku) ?? throw new ArgumentException("Product not found");

        var existingQty = _items.TryGetValue(sku, out var li) ? li.Quantity : 0;
        var available = _inventory.GetAvailable(sku);
        if (existingQty + qty > available) throw new InvalidOperationException("Insufficient inventory");

        if (_items.TryGetValue(sku, out li)) li.Add(qty);
        else _items[sku] = new LineItem(sku, p.Price, qty);
    }

    public void Remove(string sku) => _items.Remove(sku);
    public decimal Total() => _items.Values.Sum(i => i.LineTotal());
    internal IReadOnlyDictionary<string, LineItem> Items => _items;
}
