namespace Interfaces;

using Entities;
using Market;

public interface IPurchaseManager
{
    bool TryPurchase(Buyer buyer, Offer offer, decimal currentInflation);
}
