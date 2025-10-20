namespace Ecommerce.Domain;

public sealed class LineItem
{
    public string Sku { get; }
    public decimal UnitPrice { get; }
    public int Quantity { get; private set; }
    public LineItem(string sku, decimal unitPrice, int qty)
    { Sku = sku; UnitPrice = unitPrice; Quantity = qty; }
    public void Add(int qty) => Quantity += qty;
    public decimal LineTotal() => UnitPrice * Quantity;
}

public sealed class Cart
{
    private readonly ICatalog _catalog;
    private readonly Dictionary<string, LineItem> _items = new();

    public Cart(ICatalog catalog) => _catalog = catalog;

    public void Add(string sku, int qty)
    {
        if (qty <= 0) throw new ArgumentException("Quantity must be > 0");
        var p = _catalog.GetBySku(sku) ?? throw new ArgumentException("Product not found");
        if (_items.TryGetValue(sku, out var li)) li.Add(qty);
        else _items[sku] = new LineItem(sku, p.Price, qty);
    }

    public void Remove(string sku) => _items.Remove(sku);

    public decimal Total() => _items.Values.Sum(i => i.LineTotal());

    // >>> Make this PUBLIC so tests can read it
    public IReadOnlyDictionary<string, LineItem> Items => _items;
}
