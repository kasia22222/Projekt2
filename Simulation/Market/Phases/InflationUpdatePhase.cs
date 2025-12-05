namespace Market.Phases;

using System;
using Interfaces;

public class InflationUpdatePhase : ITurnPhase
{
    public void Execute(MarketSimulation simulation)
    {
        // Update current turn in bank for shock/pandemic tracking
        simulation.Bank.CurrentTurn = simulation.CurrentTurn;

        // Pandemic trigger: starts at turn 50, ends at turn 80
        if (!simulation.Bank.PandemicActive && simulation.CurrentTurn == 50)
        {
            simulation.Bank.PandemicActive = true;
            simulation.Bank.PandemicStart = simulation.CurrentTurn;
            simulation.Bank.PandemicEnd = 80;
            Console.WriteLine($"\n*** Turn {simulation.CurrentTurn}: Pandemic starts (expected until turn 80) ***\n");
        }

        simulation.Bank.UpdateInflationAndTaxes(CalculateMarketTurnover(simulation));
    }

    private decimal CalculateMarketTurnover(MarketSimulation simulation)
    {
        // Calculate turnover as the sum of transaction prices from the previous turn.
        // This reflects actual sales volume (kwotowo) rather than accumulated seller profit.
        decimal total = 0m;
        try
        {
            var lastTurn = simulation.CurrentTurn - 1;
            foreach (var tx in Services.TransactionLog.All())
            {
                if (tx.Turn == lastTurn)
                    total += tx.Price;
            }
        }
        catch
        {
            total = 0m;
        }
        return total;
    }
}
