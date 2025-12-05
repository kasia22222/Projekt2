namespace Market.Phases;

using System.Linq;
using Interfaces;
using Entities;
using Market;

public class SellerPricingPhase : ITurnPhase
{
    public void Execute(MarketSimulation simulation)
    {
        // For each seller, invoke their pricing strategy (if any), then reset metrics for the next turn
        foreach (var seller in simulation.Sellers.ToList())
        {
            try
            {
                seller.PricingStrategy?.AdjustPricing(seller, simulation);
            }
            catch
            {
                // Keep simulation robust: ignore strategy exceptions
            }

            // Reset metrics so next turn counts fresh
            seller.ResetTurnMetrics();
        }
    }
}
