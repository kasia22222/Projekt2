namespace Market;

using Entities;
using Interfaces;

public class OfferFactory : IOfferFactory
{
    public Offer CreateOffer(Product product, decimal price, int quantity, int duration)
    {
        return new Offer(product, price, quantity, duration);
    }
}
