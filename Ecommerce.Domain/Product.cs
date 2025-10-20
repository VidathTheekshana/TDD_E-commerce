namespace Ecommerce.Domain;

public sealed class Product
{
    public string Sku { get; }
    public string Name { get; }
    public decimal Price { get; }

    public Product(string sku, string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Sku and Name required");
        if (price < 0) throw new ArgumentException("Price must be non-negative");

        Sku = sku;
        Name = name;
        Price = price;
    }
}
