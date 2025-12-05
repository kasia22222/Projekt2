namespace Interfaces;

using Market;
using Entities;

public interface ISellerPricingStrategy
{
    // Adjust seller pricing (e.g., modify ProfitMargin) based on market state
    void AdjustPricing(Seller seller, MarketSimulation simulation);
}
