namespace Visitors;

using Entities;
using Interfaces;
using Strategies;

public class BuyerVisitor : IVisitor
{
    public decimal IncomeDelta { get; set; }

    public void VisitBuyer(Buyer buyer)
    {
        // Aktualizacja zasobów pieniężnych po każdej turze, np. wzrost/spadek dochodu
        buyer.Budget += IncomeDelta;

        // Przykład reakcji: jeśli inflacja wzrosła, kupujący może zmienić strategię
        if (buyer.LastKnownInflation > 0.2m)
            buyer.Strategy = new ConservativeStrategy();
    }
    public void VisitSeller(Seller seller) { }
    public void VisitProduct(Product product) { }
}