namespace Interfaces;

using System.Collections.Generic;

public interface IBuyingStrategy
{
    bool ShouldBuy(Entities.Product product, decimal currentPrice, decimal inflation, decimal budget, List<Entities.ProductType> needs);
}