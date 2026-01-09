namespace Market;

using System;
using System.Collections.Generic;
using Entities;

public class Offer : IObservable<Offer>
{
    private readonly List<IObserver<Offer>> observers = new List<IObserver<Offer>>();
    // Śledź które obserwatory (kupujący) już kupili z tej oferty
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
            // Powiadom tylko obserwatorów którzy jeszcze nie kupili z tej oferty
            if (_buyersWhoPurchased.Contains(observer))
                continue;

            observer.OnNext(this);

            // Jeśli oferta została całkowicie skonsumowana, przestań powiadamiać pozostałych
            if (Quantity <= 0) break;
        }
    }

    // Spróbuj skonsumować `amount` jednostek z tej oferty.
    // Zwraca True jeśli była wystarczająca ilość i została skonsumowana.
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

    // Zmniejsz pozostałe tury o jeden. Zwraca True jeśli oferta jest jeszcze aktywna po ticku.
    public bool Tick()
    {
        if (RemainingTurns <= 0) return false;
        RemainingTurns--;
        return RemainingTurns > 0 && Quantity > 0;
    }

    public bool IsActive => Quantity > 0 && RemainingTurns > 0;

    // Tura symulacji w której ta oferta została ostatnio opublikowana (używana dla logowania transakcji)
    public int PublishTurn { get; set; } = 0;

    public void MarkBuyerPurchased(IObserver<Offer> buyerObserver)
    {
        if (buyerObserver == null) return;
        if (!_buyersWhoPurchased.Contains(buyerObserver))
            _buyersWhoPurchased.Add(buyerObserver);
    }
}