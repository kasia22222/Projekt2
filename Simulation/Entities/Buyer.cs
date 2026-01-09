namespace Entities;

using System;
using System.Collections.Generic;
using Market;
using Interfaces;

/// <summary>
/// Reprezentuje kupującego w symulacji rynku.
/// Kupujący obserwują inflację, reaktywnie reagują na oferty sprzedawców i decydują o zakupach
/// na podstawie swojej strategii (konserwatywna, agresywna, zainteresowana luksusem)
/// </summary>
public class Buyer : IObserver<Market.InflationData>, IObserver<Market.Offer>, IElement
{
    public decimal Budget { get; set; }              // Aktualny budżet do wydania
    public decimal MonthlyIncome { get; set; } = 0m; // Dochodów otrzymywany co 30 tur
    public List<ProductType> Needs { get; set; } = new List<ProductType>(); // Typ produktów których kupujący szuka
    public IBuyingStrategy Strategy { get; set; }   // Strategia decyzji zakupowych (konserwatywna/agresywna/luksus)
    public List<Product> PurchasedProducts { get; set; } = new List<Product>(); // Historia zakupów
    public IPurchaseManager PurchaseManager { get; set; }

    private decimal _lastInflation = 0m;
    public decimal LastKnownInflation => _lastInflation;

    public Buyer(decimal initialBudget, IBuyingStrategy strategy, IPurchaseManager purchaseManager)
    {
        Budget = initialBudget;
        Strategy = strategy;
        PurchaseManager = purchaseManager;
    }

    /// <summary>
    /// Kupujący otrzymuje pensję do budżetu
    /// Wywoływane co 30 tur przez SalaryPaymentPhase
    /// </summary>
    public void ReceiveSalary()
    {
        if (MonthlyIncome <= 0) return;
        Budget += MonthlyIncome;
    }

    /// <summary>
    /// Pattern Visitor - pozwala na operacje na kupującym bez modyfikacji klasy
    /// Używane np. do zbierania statystyk lub wizualizacji
    /// </summary>
    public void Accept(IVisitor visitor) => visitor.VisitBuyer(this);

    /// <summary>
    /// Obserwator inflacji - kupujący są informowani o zmianach inflacji
    /// Inflacja wpływa na decyzje zakupowe (wyższa inflacja = mniej chęci do kupna)
    /// </summary>
    public void OnNext(InflationData inflationData)
    {
        _lastInflation = inflationData.Inflation;
    }

    /// <summary>
    /// Obserwator ofert - kupujący reaguje na nowe oferty od sprzedawców
    /// Sprawdza swoją strategię i próbuje dokonać zakupu jeśli warunki są spełnione
    /// </summary>
    public void OnNext(Offer offer)
    {
        PurchaseManager.TryPurchase(this, offer, _lastInflation);
    }

    public void OnError(Exception error) { }
    public void OnCompleted() { }
}