namespace Entities;

using System;
using System.Collections.Generic;
using Market;
using Interfaces;

public class Buyer : IObserver<Market.InflationData>, IObserver<Market.Offer>, IElement
{
    public decimal Budget { get; set; }
    // Monthly income in zł (paid every 30 turns)
    public decimal MonthlyIncome { get; set; } = 0m;
    public List<ProductType> Needs { get; set; } = new List<ProductType>();
    public IBuyingStrategy Strategy { get; set; }
    public List<Product> PurchasedProducts { get; set; } = new List<Product>();
    public IPurchaseManager PurchaseManager { get; set; }

    private decimal _lastInflation = 0m;
    public decimal LastKnownInflation => _lastInflation;

    public Buyer(decimal initialBudget, IBuyingStrategy strategy, IPurchaseManager purchaseManager)
    {
        Budget = initialBudget;
        Strategy = strategy;
        PurchaseManager = purchaseManager;
    }

    public void ReceiveSalary()
    {
        if (MonthlyIncome <= 0) return;
        Budget += MonthlyIncome;
    }

    public void Accept(IVisitor visitor) => visitor.VisitBuyer(this);

    public void OnNext(InflationData inflationData)
    {
        _lastInflation = inflationData.Inflation;
    }

    public void OnNext(Offer offer)
    {
        PurchaseManager.TryPurchase(this, offer, _lastInflation);
    }

    public void OnError(Exception error) { }
    public void OnCompleted() { }
}