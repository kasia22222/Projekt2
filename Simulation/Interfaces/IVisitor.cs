namespace Interfaces;

/// <summary>
/// Pattern Visitor - pozwala na wykonywanie operacji na entitach bez modyfikacji ich klas
/// Używany do: zbierania statystyk, obliczania cen, wizualizacji itp.
/// </summary>
public interface IVisitor
{
    /// <summary>
    /// Odwiedź kupującego i wykonaj operację
    /// </summary>
    void VisitBuyer(Entities.Buyer buyer);
    
    /// <summary>
    /// Odwiedź sprzedawcę i wykonaj operację
    /// </summary>
    void VisitSeller(Entities.Seller seller);
    
    /// <summary>
    /// Odwiedź produkt i wykonaj operację
    /// </summary>
    void VisitProduct(Entities.Product product);
}
