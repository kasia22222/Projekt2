namespace Strategies;

using Interfaces;
using Entities;
using System.Collections.Generic;

public class LuxuryStrategy : IBuyingStrategy
{
    public bool ShouldBuy(Product product, decimal price, decimal inflation, decimal budget, List<ProductType> needs)
    {
        // Allow luxury purchases if plenty of budget left and matches needs
        bool matchesNeeds = needs.Count == 0 || needs.Contains(product.Type);
        return matchesNeeds && product.Type == ProductType.Luxury && budget > price * 2 && inflation < 0.1m;
    }
}