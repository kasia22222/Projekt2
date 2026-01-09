namespace Market.Phases;

using System;
using Interfaces;

public class InflationUpdatePhase : ITurnPhase
{
    public void Execute(MarketSimulation simulation)
    {
        // Aktualizuj turę w banku dla śledzenia szoków i pandemii
        simulation.Bank.CurrentTurn = simulation.CurrentTurn;

        // Pandemia zaczyna się w turze 50, kończy w turze 80
        if (!simulation.Bank.PandemicActive && simulation.CurrentTurn == 50)
        {
            simulation.Bank.PandemicActive = true;
            simulation.Bank.PandemicStart = simulation.CurrentTurn;
            simulation.Bank.PandemicEnd = 80;
            Console.WriteLine($"\n*** Turn {simulation.CurrentTurn}: Pandemia się zaczyna (ma się skończyć w turze 80) ***\n");
        }

        simulation.Bank.UpdateInflationAndTaxes(CalculateMarketTurnover(simulation));
    }

    private decimal CalculateMarketTurnover(MarketSimulation simulation)
    {
        // Oblicz obrót jako sumę cen transakcji z poprzedniej tury.
        // Odzwierciedla rzeczywisty wolumen sprzedaży (w złotówkach) a nie skumulowany zysk sprzedawcy.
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
