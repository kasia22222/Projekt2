namespace Interfaces;

using Market;

public interface ITurnPhase
{
    void Execute(MarketSimulation simulation);
}
