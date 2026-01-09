namespace Market;

using System;
using System.Collections.Generic;

/// <summary>
/// Zawiera dane o inflacji i podatkach publikowane każdej tury
/// Obserwatorzy (kupujący, sprzedawcy) otrzymują te dane
/// </summary>
public class InflationData
{
    public decimal Inflation { get; set; }     // Inflacja (np. 0.05 = 5%)
    public decimal Taxes { get; set; }         // Podatki w złotówkach

    public InflationData(decimal inflation, decimal taxes)
    {
        Inflation = inflation;
        Taxes = taxes;
    }
}

/// <summary>
/// Bank Centralny - symuluje instytucję monetarną.
/// - Zarządza inflacją i próbuje utrzymać ją na poziomie 5%
/// - Może symulować szoki (np. nagle wzrost cen)
/// - Może symulować pandemie (spadek działalności)
/// - Informuje kupujących i sprzedawców o zmianach (Observer Pattern)
/// Inflacja wpływa na ceny, podatki i decyzje kupowych
/// </summary>
public class CentralBank : IObservable<InflationData>
{
    private readonly List<IObserver<InflationData>> observers = new List<IObserver<InflationData>>();
    public decimal Inflation { get; private set; }
    public decimal Taxes { get; private set; }
    private decimal _targetTaxRevenue;
    private decimal _lastTurnover = 0m;
    private decimal _baselineInflation = 0.05m; // Docelowa stabilna inflacja: 5%
    private Random _rng = new Random();
    public bool ShockActive { get; set; } = false; // Czy trwa szok ekonomiczny?
    public int ShockTurn { get; set; } = 0;        // Tura gdy szok się zaczął
    public bool PandemicActive { get; set; } = false; // Czy trwa pandemia?
    public int PandemicStart { get; set; } = 0;
    public int PandemicEnd { get; set; } = 0;
    public int CurrentTurn { get; set; } = 0;

    public CentralBank(decimal initialInflation, decimal initialTaxes)
    {
        Inflation = initialInflation;
        Taxes = initialTaxes;
        _targetTaxRevenue = initialTaxes;
    }

    /// <summary>
    /// Obserwator Pattern - pozwala kupującym i sprzedawcom subskrybować aktualizacje inflacji
    /// </summary>
    public IDisposable Subscribe(IObserver<InflationData> observer)
    {
        if (!observers.Contains(observer))
            observers.Add(observer);
        return new Unsubscriber<InflationData>(observers, observer);
    }

    /// <summary>
    /// Główna logika aktualizacji inflacji i podatków
    /// 
    /// Normalnie: Utrzymuj inflację na ~5%
    /// Pandemia: Inflacja spada do ~4.25% (zmniejszona aktywność)
    /// Szok: Inflacja skacze do 7.5%, potem powoli wraca do 5%
    /// 
    /// Dodawane są małe losowe fluktuacje by symulacja była bardziej realistyczna
    /// </summary>
    public void UpdateInflationAndTaxes(decimal marketTurnover)
    {
        // System stabilnej inflacji: baseline ~5%
        // Pandemia (gdy aktywna): spadek do 85% baseline'u
        // Szok (gdy aktywny): skok do 150%, potem powolny spadek

        decimal targetInflation = _baselineInflation; // Normalna: 5%

        // Pandemia ma priorytet - symuluje redukcję działalności gospodarczej
        if (PandemicActive)
        {
            int turnsSincePandemicStart = CurrentTurn - PandemicStart;
            if (turnsSincePandemicStart <= 3)
            {
                // Szybki spadek przez pierwsze 3 tury: 100% → 85% baseline'u
                decimal dropFactor = 1.0m - 0.15m * (turnsSincePandemicStart / 3m);
                targetInflation = _baselineInflation * dropFactor;
            }
            else
            {
                // Pozostań na 85% baseline'u podczas trwania pandemii (~4.25% jeśli baseline = 5%)
                targetInflation = _baselineInflation * 0.85m;
            }

            // Automatycznie wyłącz po upływie czasu
            if (CurrentTurn >= PandemicEnd)
            {
                PandemicActive = false;
            }
        }
        else if (ShockActive)
        {
            int turnsSinceShock = CurrentTurn - ShockTurn;

            // Szok: szybki skok następnie szybka dekompozycja
            if (turnsSinceShock <= 4)
            {
                // Faza szybkiego skoku (0-4 tury): 100% → 150% baseline'u (5% → 7.5%)
                decimal spikeMultiplier = 1.0m + (0.5m * turnsSinceShock / 4m);
                targetInflation = _baselineInflation * spikeMultiplier;
            }
            else if (turnsSinceShock <= 34)
            {
                // Faza powolnej dekompozycji (4-34 tury): powrót do baseline'u
                decimal decayProgress = (turnsSinceShock - 4m) / 30m; // 0→1 przez 30 tur
                decimal currentBoost = 0.5m * (1m - decayProgress); // 0.5→0
                targetInflation = _baselineInflation * (1.0m + currentBoost);
            }
            else
            {
                // Pełnie ustabilizowana po 34 turach
                targetInflation = _baselineInflation;
                ShockActive = false;
            }
        }

        // Dodaj małe losowe fluktuacje dzienne (±0.1 punktu procentowego)
        decimal dailyNoise = (decimal)(_rng.NextDouble() * 0.002 - 0.001);

        // Szybka konwergencja do celu z szumem - pozwala na szybką adaptację
        decimal alpha = 0.25m; // 25% ruchu w kierunku celu
        decimal delta = (targetInflation - Inflation) * alpha + dailyNoise;

        // Ogranicz dzienne zmiany (max 0.8 punktu procentowego na turę)
        decimal maxDailyDelta = 0.008m;
        if (delta > maxDailyDelta) delta = maxDailyDelta;
        if (delta < -maxDailyDelta) delta = -maxDailyDelta;
        
        Inflation = Math.Max(0m, Inflation + delta);
        
        _lastTurnover = marketTurnover;

        // Oblicz przychody podatkowe: Inflacja × obrót rynkowy
        decimal taxRevenue = Inflation * marketTurnover;

        // Zastosuj łagodne ograniczenie aby podatki nie skoczyły nierealistycznie
        decimal maxAllowed = _targetTaxRevenue * 3.0m; // Pozwól na 3x przeskok ale ograniczony
        Taxes = Math.Max(0m, Math.Min(taxRevenue, maxAllowed));

        // Powiadom obserwatorów o zmianach inflacji i podatków
        NotifyObservers();
    }

    /// <summary>
    /// Powiadom wszystkich obserwatorów (kupujący, sprzedawcy) o zmianach
    /// </summary>
    private void NotifyObservers()
    {
        var data = new InflationData(Inflation, Taxes);
        foreach (var observer in observers)
        {
            observer.OnNext(data);
        }
    }
}

/// <summary>
/// Generyczny pattern Unsubscriber - odpofscybuj obserwatora
/// </summary>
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