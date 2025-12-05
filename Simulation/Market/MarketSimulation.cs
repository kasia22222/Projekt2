namespace Market;

using System.Collections.Generic;
using Entities;
using Interfaces;

public class MarketSimulation
{
    public List<Seller> Sellers { get; set; } = new List<Seller>();
    public List<Buyer> Buyers { get; set; } = new List<Buyer>();
    public CentralBank Bank { get; set; }
    public List<Offer> ActiveOffers { get; set; } = new List<Offer>();
    public int CurrentTurn { get; set; } = 0;
    
    private readonly List<ITurnPhase> _turnPhases;

    public MarketSimulation(CentralBank bank, List<ITurnPhase> turnPhases)
    {
        Bank = bank;
        _turnPhases = turnPhases;
    }

    public void NextTurn()
    {
        CurrentTurn++;
        foreach (var phase in _turnPhases)
        {
            phase.Execute(this);
        }
    }
}