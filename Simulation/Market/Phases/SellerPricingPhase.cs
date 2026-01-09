namespace Market.Phases;

using System.Linq;
using Interfaces;
using Entities;
using Market;

public class SellerPricingPhase : ITurnPhase
{
    public void Execute(MarketSimulation simulation)
    {
        // Dla każdego sprzedawcy, wywołaj jego strategię wyceny (jeśli ma), a następnie zresetuj metryki do następnej tury
        foreach (var seller in simulation.Sellers.ToList())
        {
            try
            {
                seller.PricingStrategy?.AdjustPricing(seller, simulation);
            }
            catch
            {
                // Utrzymuj symulację niezawodną: ignoruj wyjątki strategii
            }

            // Zresetuj metryki aby następna tura liczyła się od świeżych wartości
            seller.ResetTurnMetrics();
        }
    }
}
