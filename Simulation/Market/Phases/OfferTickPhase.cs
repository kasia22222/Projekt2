namespace Market.Phases;

using System.Linq;
using Interfaces;

public class OfferTickPhase : ITurnPhase
{
    public void Execute(MarketSimulation simulation)
    {
        // Iterate over a copy to allow removal
        foreach (var offer in simulation.ActiveOffers.ToList())
        {
            if (!offer.IsActive)
            {
                simulation.ActiveOffers.Remove(offer);
                continue;
            }

            // Mark the offer as published this turn (for logging) and notify buyers
            offer.PublishTurn = simulation.CurrentTurn;
            foreach (var buyer in simulation.Buyers)
            {
                offer.Subscribe(buyer);
            }
            // Ensure the offer price reflects the product's current market price
            offer.Price = offer.Product.CurrentPrice;
            offer.Publish();

            // After publishing, tick the offer's remaining duration
            bool stillActive = offer.Tick();
            if (!stillActive || offer.Quantity <= 0)
            {
                // If this offer expired with remaining quantity, mark it as unsold for its seller
                if (offer.Quantity > 0)
                {
                    // find owner seller (the seller that contains this offer in its Offers collection)
                    var owner = simulation.Sellers.FirstOrDefault(s => s.Offers.Contains(offer));
                    if (owner != null)
                    {
                        owner.NotifyUnsoldOffer();
                    }
                }

                simulation.ActiveOffers.Remove(offer);
            }
        }
    }
}
