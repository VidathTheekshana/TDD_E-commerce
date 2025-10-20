namespace Ecommerce.Domain;

public interface IInventoryGateway
{
    int GetAvailable(string sku);
}
