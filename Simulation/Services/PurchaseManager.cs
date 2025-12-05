namespace Services;

using Entities;
using Interfaces;
using Market;

public class PurchaseManager : IPurchaseManager
{
    private readonly Dictionary<Product, Seller> _productSellerMap = new Dictionary<Product, Seller>();

    public void RegisterProductSeller(Product product, Seller seller)
    {
        _productSellerMap[product] = seller;
    }

    public bool TryPurchase(Buyer buyer, Offer offer, decimal currentInflation)
    {
        // First check buyer decision and affordability
        if (buyer.Strategy.ShouldBuy(offer.Product, offer.Price, currentInflation, buyer.Budget, buyer.Needs)
            && buyer.Budget >= offer.Price)
        {
            // Try to consume one unit from the offer. If another buyer already consumed it, the purchase fails.
            if (!offer.TryConsume(1))
                return false;

            // Complete transaction
            buyer.Budget -= offer.Price;
            buyer.PurchasedProducts.Add(offer.Product);

            // Record the sale for profit tracking
            if (_productSellerMap.TryGetValue(offer.Product, out var seller))
            {
                seller.RecordSale(offer.Product, offer.Price);
                // Record transaction in global log (turn comes from offer.PublishTurn)
                Services.TransactionLog.Record(new Entities.Transaction(buyer, seller, offer.Product, offer.Price, offer.PublishTurn));
            }
            // Mark that this buyer purchased from this offer so they won't be notified again
            offer.MarkBuyerPurchased(buyer);

            return true;
        }

        return false;
    }
}
