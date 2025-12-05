namespace Entities;

using System;
using System.Collections.Generic;
using Market;
using Interfaces;

public class Seller : IObserver<Market.InflationData>, IElement
{
    public List<Product> Products { get; set; } = new List<Product>();
    // Seller's own list of offers (allows multiple simultaneous offers)
    public List<Market.Offer> Offers { get; set; } = new List<Market.Offer>();
    public decimal ProfitMargin { get; set; } // e.g 0.2 => 20%
    public decimal Taxes { get; set; }
    public decimal Profit { get; private set; }
    // Pricing strategy (optional) - can be assigned externally
    public ISellerPricingStrategy PricingStrategy { get; set; }

    // Metrics tracked per turn for adaptive pricing
    public int SalesLastTurn { get; private set; } = 0;
    public int UnsoldOffersLastTurn { get; private set; } = 0;

    public Seller(decimal profitMargin)
    {
        ProfitMargin = profitMargin;
    }

    public void Accept(IVisitor visitor) => visitor.VisitSeller(this);

    public void OnNext(InflationData inflationData)
    {
        Taxes = inflationData.Taxes;
        // Could recalculate prices here
    }

    public void OnError(Exception error) { }
    public void OnCompleted() { }

    public Offer PublishOffer(Product product, int quantity, Interfaces.IOfferFactory offerFactory)
    {
        // Use seller's default duration when not specified
        var offer = offerFactory.CreateOffer(product, product.CurrentPrice, quantity, DefaultOfferDuration);
        Offers.Add(offer);
        return offer;
    }

    // Overload allowing caller to specify duration explicitly
    public Offer PublishOffer(Product product, int quantity, int duration, Interfaces.IOfferFactory offerFactory)
    {
        var offer = offerFactory.CreateOffer(product, product.CurrentPrice, quantity, duration);
        Offers.Add(offer);
        return offer;
    }

    // Default duration in turns for offers published by this seller
    public int DefaultOfferDuration { get; set; } = 1;

    public void RecordSale(Product product, decimal salePrice)
    {
        // Profit = Sale Price - Production Cost - Taxes
        decimal revenue = salePrice;
        decimal cost = product.ProductionCost;
        Profit += revenue - cost;
        NotifySale();
    }

    public void NotifySale()
    {
        SalesLastTurn++;
    }

    public void NotifyUnsoldOffer()
    {
        UnsoldOffersLastTurn++;
    }

    public void ResetTurnMetrics()
    {
        SalesLastTurn = 0;
        UnsoldOffersLastTurn = 0;
    }
}