namespace Strategies;

using Interfaces;
using Entities;
using System.Collections.Generic;

public class ConservativeStrategy : IBuyingStrategy
{
    public bool ShouldBuy(Product product, decimal price, decimal inflation, decimal budget, List<ProductType> needs)
    {
        // Buy only essentials if cheap and matches needs
        bool matchesNeeds = needs.Count == 0 || needs.Contains(product.Type);
        if (!matchesNeeds) return false;

        if (product.Type == ProductType.Essential)
        {
            // Use typical/average price for essentials: accept if current price is within allowed markup
            // relative to average market price (e.g. up to 50% above typical price),
            // or fallback to the original budget-percentage rule.
            decimal allowedMarkup = 0.5m; // 50% above average price
            bool reasonableComparedToAverage = price <= product.AveragePrice * (1 + allowedMarkup);
            bool affordableByBudgetRule = price < budget * 0.3m;
            return reasonableComparedToAverage || affordableByBudgetRule;
        }

        return false;
    }
}