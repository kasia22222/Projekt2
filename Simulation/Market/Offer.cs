namespace Market;

using System;
using System.Collections.Generic;
using Entities;

public class Offer : IObservable<Offer>
{
    private readonly List<IObserver<Offer>> observers = new List<IObserver<Offer>>();
    // Track which observers (buyers) have already purchased from this offer
    private readonly System.Collections.Generic.HashSet<IObserver<Offer>> _buyersWhoPurchased = new System.Collections.Generic.HashSet<IObserver<Offer>>();

    public Product Product { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public int Duration { get; set; }
    public int RemainingTurns { get; set; }

    public Offer(Product product, decimal price, int quantity, int duration = 1)
    {
        Product = product;
        Price = price;
        Quantity = quantity;
        Duration = duration;
        RemainingTurns = duration;
    }

    public IDisposable Subscribe(IObserver<Offer> observer)
    {
        if (!observers.Contains(observer))
            observers.Add(observer);
        return new Unsubscriber<Offer>(observers, observer);
    }

    public void Publish()
    {
        foreach (var observer in observers)
        {
            // Notify only observers who have not yet purchased from this offer
            if (_buyersWhoPurchased.Contains(observer))
                continue;

            observer.OnNext(this);

            // If the offer has been fully consumed by buyers, stop notifying remaining observers
            if (Quantity <= 0) break;
        }
    }

    // Attempts to consume `amount` units from this offer.
    // Returns true if enough quantity was available and it was consumed.
    public bool TryConsume(int amount)
    {
        if (amount <= 0) return false;
        if (Quantity >= amount)
        {
            Quantity -= amount;
            return true;
        }
        return false;
    }

    // Decrease remaining turns by one. Returns true if the offer is still active after ticking.
    public bool Tick()
    {
        if (RemainingTurns <= 0) return false;
        RemainingTurns--;
        return RemainingTurns > 0 && Quantity > 0;
    }

    public bool IsActive => Quantity > 0 && RemainingTurns > 0;

    // The simulation turn when this offer was last published (used for transaction logging)
    public int PublishTurn { get; set; } = 0;

    public void MarkBuyerPurchased(IObserver<Offer> buyerObserver)
    {
        if (buyerObserver == null) return;
        if (!_buyersWhoPurchased.Contains(buyerObserver))
            _buyersWhoPurchased.Add(buyerObserver);
    }
}