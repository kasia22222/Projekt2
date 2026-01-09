namespace Strategies;

using Entities;
using Interfaces;
using Market;

// Mała, konserwatywna strategia adaptacyjnej wyceny:
// - Jeśli sprzedawca sprzedał więcej niż `increaseThreshold` jednostek w ostatniej turze, zwiększ marżę o `step`.
// - Jeśli sprzedawca nic nie sprzedał ale miał nierozprzedane oferty, zmniejsz marżę o `step`.
// To utrzymuje korekty małe i ograniczone.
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

        // Zwiększ marżę gdy sprzedaż jest wysoka
        if (seller.SalesLastTurn >= _increaseThreshold)
        {
            seller.ProfitMargin = Math.Min(_maxMargin, seller.ProfitMargin + _step);
            return;
        }

        // Zmniejsz marżę gdy nie było sprzedaży ale były nierozprzedane oferty
        if (seller.SalesLastTurn == 0 && seller.UnsoldOffersLastTurn > 0)
        {
            seller.ProfitMargin = Math.Max(_minMargin, seller.ProfitMargin - _step);
            return;
        }

        // W przeciwnym razie pozostaw marżę bez zmian
    }
}
