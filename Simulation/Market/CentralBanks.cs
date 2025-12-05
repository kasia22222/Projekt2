namespace Market;

using System;
using System.Collections.Generic;

public class InflationData
{
    public decimal Inflation { get; set; }
    public decimal Taxes { get; set; }

    public InflationData(decimal inflation, decimal taxes)
    {
        Inflation = inflation;
        Taxes = taxes;
    }
}

public class CentralBank : IObservable<InflationData>
{
    private readonly List<IObserver<InflationData>> observers = new List<IObserver<InflationData>>();
    public decimal Inflation { get; private set; }
    public decimal Taxes { get; private set; }
    private decimal _targetTaxRevenue;
    private decimal _lastTurnover = 0m;
    private decimal _baselineInflation = 0.05m; // target stable 5%
    private Random _rng = new Random();
    public bool ShockActive { get; set; } = false;
    public int ShockTurn { get; set; } = 0; // turn when shock started
    public bool PandemicActive { get; set; } = false;
    public int PandemicStart { get; set; } = 0;
    public int PandemicEnd { get; set; } = 0;
    public int CurrentTurn { get; set; } = 0;

    public CentralBank(decimal initialInflation, decimal initialTaxes)
    {
        Inflation = initialInflation;
        Taxes = initialTaxes;
        _targetTaxRevenue = initialTaxes;
    }

    public IDisposable Subscribe(IObserver<InflationData> observer)
    {
        if (!observers.Contains(observer))
            observers.Add(observer);
        return new Unsubscriber<InflationData>(observers, observer);
    }

    public void UpdateInflationAndTaxes(decimal marketTurnover)
    {
        // Stable inflation system: baseline ~5%
        // Pandemic (turn 50-80): sharp drop
        // 500+ shock: spike then decay (handled after pandemic block)

        decimal targetInflation = _baselineInflation; // normally 5%

        // Pandemic has priority (sharp drop then recovery after end)
        if (PandemicActive)
        {
            int turnsSincePandemicStart = CurrentTurn - PandemicStart;
            if (turnsSincePandemicStart <= 3)
            {
                // Rapid drop over first 3 turns by 15% (85% of baseline)
                decimal dropFactor = 1.0m - 0.15m * (turnsSincePandemicStart / 3m); // 1.0 → 0.85
                targetInflation = _baselineInflation * dropFactor;
            }
            else
            {
                // Stay at 85% of baseline during pandemic (~4.25% if baseline is 5%)
                targetInflation = _baselineInflation * 0.85m;
            }

            // Auto-disable after end
            if (CurrentTurn >= PandemicEnd)
            {
                PandemicActive = false;
            }
        }
        else if (ShockActive)
        {
            int turnsSinceShock = CurrentTurn - ShockTurn;

            // Fast spike: first 4 turns see rapid increase to peak
            // Then fast decay back to baseline over next 30 turns
            if (turnsSinceShock <= 4)
            {
                // Rapid spike phase (0-4 days): 1.0 → 1.5
                decimal spikeMultiplier = 1.0m + (0.5m * turnsSinceShock / 4m);
                targetInflation = _baselineInflation * spikeMultiplier;
            }
            else if (turnsSinceShock <= 34)
            {
                // Fast decay phase (4-34 days): return to baseline
                decimal decayProgress = (turnsSinceShock - 4m) / 30m; // 0→1 over 30 turns
                decimal currentBoost = 0.5m * (1m - decayProgress); // 0.5→0
                targetInflation = _baselineInflation * (1.0m + currentBoost);
            }
            else
            {
                // Fully stabilized back to baseline after 34 turns
                targetInflation = _baselineInflation;
                ShockActive = false; // deactivate shock tracking
            }
        }

        // Add small random daily fluctuations (±0.001 = ±0.1 percentage point)
        decimal dailyNoise = (decimal)(_rng.NextDouble() * 0.002 - 0.001);

        // Faster convergence toward target with noise
        decimal alpha = 0.25m; // increased responsiveness for faster reaction
        decimal delta = (targetInflation - Inflation) * alpha + dailyNoise;

        // Allow larger daily changes for faster shock response (max 0.008 per day)
        decimal maxDailyDelta = 0.008m;
        if (delta > maxDailyDelta) delta = maxDailyDelta;
        if (delta < -maxDailyDelta) delta = -maxDailyDelta;
        
        Inflation = Math.Max(0m, Inflation + delta);
        
        _lastTurnover = marketTurnover;

        // Compute tax revenue as Inflation * marketTurnover (kwotowo)
        decimal taxRevenue = Inflation * marketTurnover;

        // Apply mild smoothing/clamping so Taxes doesn't swing unrealistically
        decimal maxAllowed = _targetTaxRevenue * 3.0m; // allow some overshoot but bounded
        Taxes = Math.Max(0m, Math.Min(taxRevenue, maxAllowed));

        // Notify observers with current inflation and computed tax revenue (kwota)
        NotifyObservers();
    }

    private void NotifyObservers()
    {
        var data = new InflationData(Inflation, Taxes);
        foreach (var observer in observers)
        {
            observer.OnNext(data);
        }
    }
}

// Generic unsubscriber pattern
public class Unsubscriber<T> : IDisposable
{
    private readonly List<IObserver<T>> _observers;
    private readonly IObserver<T> _observer;

    public Unsubscriber(List<IObserver<T>> observers, IObserver<T> observer)
    {
        _observers = observers;
        _observer = observer;
    }

    public void Dispose()
    {
        if (_observer != null && _observers.Contains(_observer))
            _observers.Remove(_observer);
    }
}