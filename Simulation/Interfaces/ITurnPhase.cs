namespace Interfaces;

using Market;

/// <summary>
/// Interfejs dla faz tury
/// Każda faza wykonuje konkretne zadanie w symulacji (inflacja, ceny, oferty, transakcje)
/// Fazy są wykonywane sekwencyjnie w każdej turze
/// </summary>
public interface ITurnPhase
{
    /// <summary>
    /// Wykonaj fazę - ma dostęp do całej symulacji i może modyfikować jej stan
    /// </summary>
    void Execute(MarketSimulation simulation);
}
