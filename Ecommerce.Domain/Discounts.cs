using System.Linq;

namespace Ecommerce.Domain;

public interface IDiscountRule
{
    decimal ComputeDiscount(IReadOnlyDictionary<string, LineItem> items, decimal subtotal);
}

public sealed record DiscountedTotal(decimal Subtotal, decimal DiscountTotal, decimal FinalTotal);

public sealed class BulkQuantityRule : IDiscountRule
{
    private readonly int _minQty;
    private readonly decimal _percent;
    public BulkQuantityRule(int minQty, decimal percent)
    { _minQty = minQty; _percent = percent; }

    public decimal ComputeDiscount(IReadOnlyDictionary<string, LineItem> items, decimal subtotal)
    {
        decimal disc = 0m;
        foreach (var li in items.Values)
            if (li.Quantity >= _minQty)
                disc += li.LineTotal() * _percent;
        return disc;
    }
}

public sealed class OrderTotalRule : IDiscountRule
{
    private readonly decimal _threshold, _percent;
    public OrderTotalRule(decimal threshold, decimal percent)
    { _threshold = threshold; _percent = percent; }

    public decimal ComputeDiscount(IReadOnlyDictionary<string, LineItem> items, decimal subtotal)
        => subtotal >= _threshold ? subtotal * _percent : 0m;
}

public sealed class DiscountEngine
{
    private readonly IReadOnlyList<IDiscountRule> _rules;
    public DiscountEngine(IEnumerable<IDiscountRule> rules) => _rules = rules.ToList();

    public DiscountedTotal Apply(IReadOnlyDictionary<string, LineItem> items, decimal subtotal)
    {
        var discount = _rules.Sum(r => r.ComputeDiscount(items, subtotal));
        return new DiscountedTotal(subtotal, discount, subtotal - discount);
    }
}
