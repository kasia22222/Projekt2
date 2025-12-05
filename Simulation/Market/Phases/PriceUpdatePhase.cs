namespace Market.Phases;

using Interfaces;
using Visitors;

public class PriceUpdatePhase : ITurnPhase
{
    public void Execute(MarketSimulation simulation)
    {
        var priceVisitor = new PriceVisitor { CurrentInflation = simulation.Bank.Inflation };
        foreach (var seller in simulation.Sellers)
            seller.Accept(priceVisitor);
    }
}
