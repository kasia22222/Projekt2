namespace Market.Phases;

using System.Linq;
using Interfaces;

public class OfferTickPhase : ITurnPhase
{
    public void Execute(MarketSimulation simulation)
    {
        // Iteruj po kopii aby umożliwić usunięcie
        foreach (var offer in simulation.ActiveOffers.ToList())
        {
            if (!offer.IsActive)
            {
                simulation.ActiveOffers.Remove(offer);
                continue;
            }

            // Oznacz ofertę jako opublikowaną w tej turze (dla logowania) i powiadom kupujących
            offer.PublishTurn = simulation.CurrentTurn;
            foreach (var buyer in simulation.Buyers)
            {
                offer.Subscribe(buyer);
            }
            // Upewnij się że cena oferty odzwierciedla aktualną cenę rynkową produktu
            offer.Price = offer.Product.CurrentPrice;
            offer.Publish();

            // Po publikacji, zmniejsz pozostały czas trwania oferty
            bool stillActive = offer.Tick();
            if (!stillActive || offer.Quantity <= 0)
            {
                // Jeśli ta oferta wygasła z pozostałą ilością, oznacz ją jako nierozprzedaną dla sprzedawcy
                if (offer.Quantity > 0)
                {
                    // Znajdź sprzedawcę właściciela (sprzedawcę który ma tę ofertę w Offers)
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
