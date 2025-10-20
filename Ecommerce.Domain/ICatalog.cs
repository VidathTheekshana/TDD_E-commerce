namespace Ecommerce.Domain;

public interface ICatalog
{
    Product? GetBySku(string sku);
}
