namespace Strategies;

using Entities;
using Interfaces;
using Market;

// A small, conservative adaptive pricing strategy:
// - If the seller sold more than `increaseThreshold` units last turn, raise margin by `step`.
// - If the seller had no sales and had unsold offers last turn, reduce margin by `step`.
// This keeps adjustments small and bounded.
public class SimpleAdaptivePricingStrategy : ISellerPricingStrategy
{
    private readonly decimal _step;
    private readonly int _increaseThreshold;
    private readonly decimal _minMargin;
    private readonly decimal _maxMargin;

    public SimpleAdaptivePricingStrategy(decimal step = 0.02m, int increaseThreshold = 2, decimal minMargin = 0.00m, decimal maxMargin = 0.5m)
    {
        _step = step;
        _increaseThreshold = increaseThreshold;
        _minMargin = minMargin;
        _maxMargin = maxMargin;
    }

    public void AdjustPricing(Seller seller, MarketSimulation simulation)
    {
        if (seller == null) return;

        // Increase margin when sales are strong
        if (seller.SalesLastTurn >= _increaseThreshold)
        {
            seller.ProfitMargin = Math.Min(_maxMargin, seller.ProfitMargin + _step);
            return;
        }

        // Decrease margin when there were no sales but unsold offers
        if (seller.SalesLastTurn == 0 && seller.UnsoldOffersLastTurn > 0)
        {
            seller.ProfitMargin = Math.Max(_minMargin, seller.ProfitMargin - _step);
            return;
        }

        // Otherwise, leave margin unchanged
    }
}
