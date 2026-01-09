namespace Observers;

using System;
using Market;

public class OfferObserver : IObserver<Offer>
{
    public Offer? LastOffer { get; private set; }
    public void OnNext(Offer value)
    {
        LastOffer = value;
        // Logika: np. trigger do decyzji zakupowej, zapis/analiza historii cen
    }
    public void OnError(Exception error) { }
    public void OnCompleted() { }
}