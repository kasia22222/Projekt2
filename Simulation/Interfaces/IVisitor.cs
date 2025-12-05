namespace Interfaces;

public interface IVisitor
{
    void VisitBuyer(Entities.Buyer buyer);
    void VisitSeller(Entities.Seller seller);
    void VisitProduct(Entities.Product product);
}
