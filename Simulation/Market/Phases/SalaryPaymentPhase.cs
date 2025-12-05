namespace Market.Phases;

using System;
using System.Linq;
using Interfaces;

public class SalaryPaymentPhase : ITurnPhase
{
    private readonly int _daysPerMonth;
    private readonly int _benefit500Turn; // turn when 500+ is introduced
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

        // Check if 500+ benefit should be introduced
        if (!_benefit500Activated && simulation.CurrentTurn == _benefit500Turn)
        {
            _benefit500Activated = true;
            simulation.Bank.ShockActive = true;
            simulation.Bank.ShockTurn = simulation.CurrentTurn;
            Console.WriteLine($"\n*** Turn {simulation.CurrentTurn}: 500+ benefit introduced! ***\n");
        }

        // Pay monthly salaries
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

        // Pay 500+ benefit (monthly, to ~40% of buyers with lower budgets)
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
