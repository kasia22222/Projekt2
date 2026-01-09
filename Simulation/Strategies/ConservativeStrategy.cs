namespace Strategies;

using Interfaces;
using Entities;
using System.Collections.Generic;

/// <summary>
/// Strategia konserwatywna - kupujący oszczędny, ostrożny.
/// Kupuje produkty TYLKO jeśli:
/// 1. Pasują do jego potrzeb (essential/luxury)
/// 2. Cena jest rozsądna w stosunku do średniej rynkowej
/// 3. Stać go na zakup (w granicach budżetu)
/// Ta strategia minimalizuje ryzyko, nawet jeśli oznacza mało zakupów
/// </summary>
public class ConservativeStrategy : IBuyingStrategy
{
    /// <summary>
    /// Decyduje czy kupować produkt w danej cenie
    /// </summary>
    public bool ShouldBuy(Product product, decimal price, decimal inflation, decimal budget, List<ProductType> needs)
    {
        // Krok 1: Sprawdzenie czy produkt pasuje do potrzeb kupującego
        bool matchesNeeds = needs.Count == 0 || needs.Contains(product.Type);
        if (!matchesNeeds) return false;

        // Krok 2: Jeśli to produkt podstawowy, aplikuj bardziej łagodne warunki
        if (product.Type == ProductType.Essential)
        {
            // Strategia: akceptuj cenę jeśli jest w rozsądnych granicach
            // 50% nad średnią cenę rynkową (jeśli znana) LUB mniej niż 30% budżetu
            decimal allowedMarkup = 0.5m; // 50% marginesu nad średnią
            bool reasonableComparedToAverage = price <= product.AveragePrice * (1 + allowedMarkup);
            bool affordableByBudgetRule = price < budget * 0.3m;
            return reasonableComparedToAverage || affordableByBudgetRule;
        }

        // Krok 3: Produkty luksusowe - nie kupuj (konserwatysta nie kupuje luksus)
        return false;
    }
}