namespace Entities;

using System;
using System.Collections.Generic;
using Market;
using Interfaces;
using Strategies;

/// <summary>
/// Reprezentuje sprzedawcę w symulacji rynku.
/// Sprzedawcy zarządzają produktami, publikują oferty, dostosowują ceny na podstawie inflacji
/// i zysków. Śledzi sprzedaż i nierozprzedane oferty w każdej turze.
/// </summary>
public class Seller : IObserver<Market.InflationData>, IElement
{
    public List<Product> Products { get; set; } = new List<Product>();
    public List<Market.Offer> Offers { get; set; } = new List<Market.Offer>(); // Aktywne oferty sprzedawcy
    public decimal ProfitMargin { get; set; } // np. 0.2 = 20% marża
    public decimal Taxes { get; set; }        // Podatki nałożone na sprzedawcę
    public decimal Profit { get; private set; } // Skumulowany zysk
    // Strategia adaptacyjna - sprzedawca dostosowuje ceny na podstawie popytu
    public ISellerPricingStrategy? PricingStrategy { get; set; }

    // Metryki śledzące sprzedaż w ostatniej turze - używane do adaptacji cen
    public int SalesLastTurn { get; private set; } = 0;
    public int UnsoldOffersLastTurn { get; private set; } = 0;

    public Seller(decimal profitMargin)
    {
        ProfitMargin = profitMargin;
        PricingStrategy = new SimpleAdaptivePricingStrategy();
    }

    /// <summary>
    /// Pattern Visitor - umożliwia operacje na sprzedawcy (np. obliczanie cen)
    /// </summary>
    public void Accept(IVisitor visitor) => visitor.VisitSeller(this);

    /// <summary>
    /// Obserwator inflacji - sprzedawca jest informowany o zmianach podatków
    /// Podatki wpływają na finalną cenę produktu
    /// </summary>
    public void OnNext(InflationData inflationData)
    {
        Taxes = inflationData.Taxes;
        // Tutaj mogą być dostosowywane ceny na podstawie inflacji
    }

    public void OnError(Exception error) { }
    public void OnCompleted() { }

    /// <summary>
    /// Publikuje ofertę produktu z domyślnym czasem trwania
    /// </summary>
    public Offer PublishOffer(Product product, int quantity, Interfaces.IOfferFactory offerFactory)
    {
        var offer = offerFactory.CreateOffer(product, product.CurrentPrice, quantity, DefaultOfferDuration);
        Offers.Add(offer);
        return offer;
    }

    /// <summary>
    /// Publikuje ofertę z jawnie określonym czasem trwania
    /// Czas określa jak wiele tur oferta będzie aktywna
    /// </summary>
    public Offer PublishOffer(Product product, int quantity, int duration, Interfaces.IOfferFactory offerFactory)
    {
        var offer = offerFactory.CreateOffer(product, product.CurrentPrice, quantity, duration);
        Offers.Add(offer);
        return offer;
    }

    /// <summary>
    /// Domyślny czas trwania oferty w turach (ile tur oferta jest aktywna)
    /// </summary>
    public int DefaultOfferDuration { get; set; } = 1;

    /// <summary>
    /// Rejestruje sprzedaż i aktualizuje zysk
    /// Zysk = Cena sprzedaży - Koszt produkcji
    /// (Podatki są już uwzględnione w cenie)
    /// </summary>
    public void RecordSale(Product product, decimal salePrice)
    {
        decimal revenue = salePrice;
        decimal cost = product.ProductionCost;
        Profit += revenue - cost;
        NotifySale();
    }

    /// <summary>
    /// Rejestruje udaną sprzedaż do metryk tury
    /// Używane do śledzenia popytu dla adaptacji cen
    /// </summary>
    public void NotifySale()
    {
        SalesLastTurn++;
    }

    /// <summary>
    /// Rejestruje nierozprzedaną ofertę
    /// Wysoka liczba nierozprzedanych ofert sugeruje zbyt wysokie ceny
    /// </summary>
    public void NotifyUnsoldOffer()
    {
        UnsoldOffersLastTurn++;
    }

    /// <summary>
    /// Resetuje liczniki tury - wywoływane na koniec każdej tury
    /// Pozwala na śledzenie sprzedaży i adaptację cen w następnej turze
    /// </summary>
    public void ResetTurnMetrics()
    {
        SalesLastTurn = 0;
        UnsoldOffersLastTurn = 0;
    }
}