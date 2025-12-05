namespace Visitors;

using Entities;
using System;
using Interfaces;

public class PriceVisitor : IVisitor
{
    public decimal CurrentInflation { get; set; }
    public void VisitSeller(Seller seller)
    {
        foreach (var product in seller.Products)
        {
            decimal basePrice = product.ProductionCost;
            // Cena produktu: [koszt wytworzenia] * (1 + marża) * (1 + inflacja) + podatki
            decimal calculated = basePrice
                * (1 + seller.ProfitMargin)
                * (1 + CurrentInflation)
                + seller.Taxes;

            // Jeśli produkt luksusowy, sprzedawca może ustawić wyższą marżę
            if (product.Type == ProductType.Luxury)
                calculated *= 1.2m;

            // Zapobiegaj cenom poniżej kosztu produkcji (minPrice) i ekstremalnym wartościom
            decimal minPrice = basePrice;
            decimal safePrice = Math.Max(minPrice, calculated);

            // Zaokrąglanie do 2 miejsc (waluta: zł)
            product.CurrentPrice = Math.Round(safePrice, 2, System.MidpointRounding.AwayFromZero);

            // Update average (typowa) cena jako ruchoma średnia (alpha = 0.1)
            // Dzięki temu mamy „typową cenę rynku” do porównań w strategiach kupujących.
            decimal alpha = 0.1m;
            product.AveragePrice = Math.Round(product.AveragePrice * (1 - alpha) + product.CurrentPrice * alpha, 2, MidpointRounding.AwayFromZero);
        }
    }
    public void VisitBuyer(Buyer buyer) { }
    public void VisitProduct(Product product) { }
}