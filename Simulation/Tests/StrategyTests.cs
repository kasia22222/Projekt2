namespace Tests;

using Entities;
using Strategies;
using Services;
using Xunit;

public class StrategyTests
{
    [Fact]
    public void AggressiveStrategy_BuysDespiteInflation()
    {
        var purchaseManager = new PurchaseManager();
        var buyer = new Buyer(150m, new AggressiveStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Luxury);
        var product = new Product("Radio", ProductType.Luxury, 40m) { CurrentPrice = 70m };

        // Agresywny kupujący kupi jeśli stać go i inflacja nie jest bardzo wysoka:
        bool shouldBuy = buyer.Strategy.ShouldBuy(product, product.CurrentPrice, 0.19m, buyer.Budget, buyer.Needs);
        Assert.True(shouldBuy);
    }
}