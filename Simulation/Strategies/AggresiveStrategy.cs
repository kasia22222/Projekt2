namespace Strategies;

using Interfaces;
using Entities;
using System.Collections.Generic;

public class AggressiveStrategy : IBuyingStrategy
{
    public bool ShouldBuy(Product product, decimal price, decimal inflation, decimal budget, List<ProductType> needs)
    {
        // Buy if it matches needs, budget allows, and inflation not too high
        bool matchesNeeds = needs.Count == 0 || needs.Contains(product.Type);
        return matchesNeeds && budget >= price && inflation < 0.2m;
    }
}