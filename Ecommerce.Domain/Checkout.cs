namespace Ecommerce.Domain;

public sealed record CheckoutResult(bool Success, decimal? AmountCharged = null, string? Error = null);

public sealed class CheckoutService
{
    private readonly IInventoryGateway _inventory;
    private readonly DiscountEngine _discounts;
    private readonly IPaymentGateway _payments;

    public CheckoutService(IInventoryGateway inv, DiscountEngine discounts, IPaymentGateway payments)
    { _inventory = inv; _discounts = discounts; _payments = payments; }

    private void ValidateAvailability(IReadOnlyDictionary<string, LineItem> items)
    {
        foreach (var li in items.Values)
            if (li.Quantity > _inventory.GetAvailable(li.Sku))
                throw new InvalidOperationException($"Insufficient inventory for {li.Sku}");
    }

    public CheckoutResult Checkout(IReadOnlyDictionary<string, LineItem> items, decimal subtotal, string token)
    {
        try
        {
            ValidateAvailability(items);
            var totals = _discounts.Apply(items, subtotal);
            _payments.Charge(totals.FinalTotal, token);
            return new CheckoutResult(true, totals.FinalTotal);
        }
        catch (Exception ex)
        {
            var msg = ex.Message.Contains("declined", StringComparison.OrdinalIgnoreCase) ||
                      ex.Message.Contains("payment", StringComparison.OrdinalIgnoreCase)
                      ? $"Payment error: {ex.Message}" : ex.Message;
            return new CheckoutResult(false, null, msg);
        }
    }
}
