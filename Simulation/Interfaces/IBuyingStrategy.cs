namespace Interfaces;

using System.Collections.Generic;

/// <summary>
/// Interfejs dla strategii zakupowych
/// Kupujący mogą mieć różne strategie: konserwatywne, agresywne, zainteresowane luksusem
/// Każda strategia decyduje inaczej czy zakupić produkt na danej cenie
/// </summary>
public interface IBuyingStrategy
{
    /// <summary>
    /// Decyduje czy kupować produkt
    /// 
    /// Parametry:
    /// - product: Produkt 
    /// - currentPrice: Obecna cena produktu
    /// - inflation: Obecna inflacja (może wpłynąć na decyzję)
    /// - budget: Dostępny budżet kupującego
    /// - needs: Lista typów produktów które kupujący szuka
    /// 
    /// Zwraca: True jeśli kupujący chce kupić, False jeśli nie
    /// </summary>
    bool ShouldBuy(Entities.Product product, decimal currentPrice, decimal inflation, decimal budget, List<Entities.ProductType> needs);
}