namespace Services;

using Entities;
using Interfaces;
using Market;

/// <summary>
/// Zarządza całym procesem zakupów w symulacji.
/// - Mapuje produkty do sprzedawców
/// - Orkestruje proces decyzji kupującego
/// - Rejestruje transakcje i zyski sprzedawcy
/// - Śledzi historię zakupów
/// </summary> 
public class PurchaseManager : IPurchaseManager
{
    // Mapa produktu -> sprzedawca (dla każdego produktu znamy jego producenta)
    private readonly Dictionary<Product, Seller> _productSellerMap = new Dictionary<Product, Seller>();

    /// <summary>
    /// Rejestruje mapowanie produktu do sprzedawcy
    /// Musi być wywołane podczas inicjalizacji dla każdego produktu
    /// </summary>
    public void RegisterProductSeller(Product product, Seller seller)
    {
        _productSellerMap[product] = seller;
    }

    /// <summary>
    /// Główna logika procesu zakupu.
    /// 1. Sprawdza czy kupujący chce kupić (strategia + budżet)
    /// 2. Konsumuje jednostkę z oferty (mogą być rywale)
    /// 3. Rejestruje transakcję i zysk sprzedawcy
    /// 4. Śledzi historię zakupów
    /// 
    /// Zwraca True jeśli zakup się powiódł
    /// </summary>
    public bool TryPurchase(Buyer buyer, Offer offer, decimal currentInflation)
    {
        // Krok 1: Sprawdzenie decyzji kupującego
        // Strategia kupującego decyduje czy chce ten produkt
        // oraz czy stać go na zakup (budget >= cena)
        if (buyer.Strategy.ShouldBuy(offer.Product, offer.Price, currentInflation, buyer.Budget, buyer.Needs)
            && buyer.Budget >= offer.Price)
        {
            // Krok 2: Próba konsumpcji jednostki z oferty
            // Może się nie powieść jeśli inny kupujący już ją wziął (race condition)
            if (!offer.TryConsume(1))
                return false;

            // Krok 3: Realizacja transakcji
            // Odejmij cenę z budżetu kupującego
            buyer.Budget -= offer.Price;
            // Dodaj produkt do historii zakupów
            buyer.PurchasedProducts.Add(offer.Product);

            // Krok 4: Rejestracja u sprzedawcy
            // Zaktualizuj zysk sprzedawcy i rejestruj transakcję
            if (_productSellerMap.TryGetValue(offer.Product, out var seller))
            {
                // Sprzedawca zapisuje zysk (cena sprzedaży - koszt produkcji)
                seller.RecordSale(offer.Product, offer.Price);
                // Globalne śledztwo wszystkich transakcji (dla analiz i logów)
                Services.TransactionLog.Record(new Entities.Transaction(buyer, seller, offer.Product, offer.Price, offer.PublishTurn));
            }
            // Oznacz że kupujący już kupił z tej oferty (aby nie powiadamiana go znowu)
            offer.MarkBuyerPurchased(buyer);

            return true;
        }

        return false;
    }
}
