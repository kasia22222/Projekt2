namespace Market.Phases;

using System;
using System.Linq;
using Interfaces;

public class SalaryPaymentPhase : ITurnPhase
{
    private readonly int _daysPerMonth;
    private readonly int _benefit500Turn; // tura kiedy świadczenie 500+ jest wdrażane
    private readonly decimal _benefit500Amount = 500m;
    private bool _benefit500Activated = false;

    public SalaryPaymentPhase(int daysPerMonth = 30, int benefit500Turn = 50)
    {
        _daysPerMonth = daysPerMonth;
        _benefit500Turn = benefit500Turn;
    }

    public void Execute(MarketSimulation simulation)
    {
        if (simulation == null) return;

        // Sprawdzenie czy świadczenie 500+ powinno zostać wdrażane
        if (!_benefit500Activated && simulation.CurrentTurn == _benefit500Turn)
        {
            _benefit500Activated = true;
            simulation.Bank.ShockActive = true;
            simulation.Bank.ShockTurn = simulation.CurrentTurn;
            Console.WriteLine($"\n*** Turn {simulation.CurrentTurn}: Świadczenie 500+ zostało wprowadzone! ***\n");
        }

        // Wypłać miesięczne pensje
        if (simulation.CurrentTurn % _daysPerMonth == 0)
        {
            foreach (var buyer in simulation.Buyers)
            {
                try
                {
                    buyer.ReceiveSalary();
                }
                catch { }
            }
        }

        // Wypłać świadczenie 500+ (co miesiąc, do ~40% kupujących z niższymi budżetami)
        if (_benefit500Activated && simulation.CurrentTurn % _daysPerMonth == 0)
        {
            var eligibleBuyers = simulation.Buyers
                .OrderBy(b => b.Budget)
                .Take((int)(simulation.Buyers.Count * 0.4))
                .ToList();
            
            foreach (var buyer in eligibleBuyers)
            {
                buyer.Budget += _benefit500Amount;
            }
        }
    }
}
