namespace Tests;

using Entities;
using Strategies;
using Services;
using Xunit;

public class BuyerTests
{
    [Fact]
    public void Buyer_LuxuryStrategy_DoesNotBuyIfInflationHigh()
    {
        var purchaseManager = new PurchaseManager();
        var buyer = new Buyer(500m, new LuxuryStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Luxury);
        buyer.OnNext(new Market.InflationData(0.25m, 0m));
        var product = new Product("Perfume", ProductType.Luxury, 100m) { CurrentPrice = 200m };

        bool shouldBuy = buyer.Strategy.ShouldBuy(product, product.CurrentPrice, buyer.LastKnownInflation, buyer.Budget, buyer.Needs);
        Assert.False(shouldBuy);
    }

    [Fact]
    public void Buyer_ConservativeStrategy_BuysEssentialIfBudgetSuffices()
    {
        var purchaseManager = new PurchaseManager();
        var buyer = new Buyer(100m, new ConservativeStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Essential);
        buyer.OnNext(new Market.InflationData(0.05m, 0m));
        var product = new Product("Bread", ProductType.Essential, 10m) { CurrentPrice = 25m };

        bool shouldBuy = buyer.Strategy.ShouldBuy(product, product.CurrentPrice, buyer.LastKnownInflation, buyer.Budget, buyer.Needs);
        Assert.True(shouldBuy);
    }

    [Fact]
    public void Buyer_DoesNotBuyProductNotInNeeds()
    {
        var purchaseManager = new PurchaseManager();
        var buyer = new Buyer(500m, new AggressiveStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Essential); // Only needs essentials
        var product = new Product("Perfume", ProductType.Luxury, 100m) { CurrentPrice = 150m };

        bool shouldBuy = buyer.Strategy.ShouldBuy(product, product.CurrentPrice, 0.05m, buyer.Budget, buyer.Needs);
        Assert.False(shouldBuy);
    }
}