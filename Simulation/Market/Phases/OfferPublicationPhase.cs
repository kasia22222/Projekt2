namespace Market.Phases;

using System.Linq;
using Interfaces;

public class OfferPublicationPhase : ITurnPhase
{
    private readonly IOfferFactory _offerFactory;

    public OfferPublicationPhase(IOfferFactory offerFactory)
    {
        _offerFactory = offerFactory;
    }

    public void Execute(MarketSimulation simulation)
    {
        var rng = new System.Random();
        
        foreach (var seller in simulation.Sellers)
        {
            // Remove expired offers from seller's list
            seller.Offers.RemoveAll(o => !o.IsActive);
            
            // For each product without an active offer, create a new one
            foreach (var product in seller.Products)
            {
                bool hasActiveOffer = seller.Offers.Any(o => o.Product == product && o.IsActive);
                
                if (!hasActiveOffer)
                {
                    // Create new offer with random quantity and duration
                    int qty = rng.Next(1, 20);
                    int duration = rng.Next(5, 60);
                    var newOffer = seller.PublishOffer(product, qty, duration, _offerFactory);
                }
            }
            
            // Ensure all active seller offers are in simulation's active offers list
            foreach (var offer in seller.Offers)
            {
                if (offer.IsActive && !simulation.ActiveOffers.Contains(offer))
                {
                    simulation.ActiveOffers.Add(offer);
                }
            }
        }
    }
}
