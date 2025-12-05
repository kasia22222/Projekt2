namespace Interfaces;

using Entities;
using Market;

public interface IOfferFactory
{
    Offer CreateOffer(Product product, decimal price, int quantity, int duration);
}
