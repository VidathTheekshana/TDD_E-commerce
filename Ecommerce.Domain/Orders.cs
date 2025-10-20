using System;
using System.Linq;
using System.Collections.Generic;

namespace Ecommerce.Domain;

public sealed record OrderItem(string Sku, decimal UnitPrice, int Quantity);

public sealed record Order(IReadOnlyList<OrderItem> Items, decimal Total, DateTimeOffset CreatedAt);

public interface IOrdersRepository
{
    void Save(Order order);
}

public sealed class InMemoryOrdersRepository : IOrdersRepository
{
    public readonly List<Order> Saved = new();
    public void Save(Order order) => Saved.Add(order);
}

public sealed class CheckoutWithOrders
{
    private readonly IInventoryGateway _inventory;
    private readonly DiscountEngine _discounts;
    private readonly IPaymentGateway _payments;
    private readonly IOrdersRepository _orders;

    public CheckoutWithOrders(
        IInventoryGateway inv,
        DiscountEngine discounts,
        IPaymentGateway payments,
        IOrdersRepository orders)
    {
        _inventory = inv;
        _discounts = discounts;
        _payments = payments;
        _orders = orders;
    }

    private void ValidateAvailability(IReadOnlyDictionary<string, LineItem> items)
    {
        foreach (var li in items.Values)
            if (li.Quantity > _inventory.GetAvailable(li.Sku))
                throw new InvalidOperationException($"Insufficient inventory for {li.Sku}");
    }

    public CheckoutResult Checkout(
        IReadOnlyDictionary<string, LineItem> items,
        decimal subtotal,
        string token)
    {
        try
        {
            ValidateAvailability(items);
            var totals = _discounts.Apply(items, subtotal);
            _payments.Charge(totals.FinalTotal, token);

            var order = new Order(
                Items: items.Values
                            .Select(li => new OrderItem(li.Sku, li.UnitPrice, li.Quantity))
                            .ToList(),
                Total: totals.FinalTotal,
                CreatedAt: DateTimeOffset.UtcNow
            );

            _orders.Save(order);
            return new CheckoutResult(true, totals.FinalTotal);
        }
        catch (Exception ex)
        {
            return new CheckoutResult(false, null, ex.Message);
        }
    }
}
