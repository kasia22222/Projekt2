namespace Market;

using System.Collections.Generic;
using Entities;
using Interfaces;

/// <summary>
/// Główna klasa symulacji rynku.
/// Zarządza wszystkimi uczestnikami rynku (kupujący, sprzedawcy) i wykonuje tury symulacji
/// Każda tura składa się z sekwencji faz (inflacja, ceny, oferty, transakcje)
/// </summary>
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

    /// <summary>
    /// Wykonuje jedną turę symulacji poprzez uruchomienie wszystkich faz w sekwencji
    /// Fazy wykonują się w kolejności: inflacja → ceny → oferty → transakcje
    /// </summary>
    public void NextTurn()
    {
        CurrentTurn++;
        // Każda faza ma dostęp do całej symulacji i może modyfikować jej stan
        foreach (var phase in _turnPhases)
        {
            phase.Execute(this);
        }
    }
}