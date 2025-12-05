namespace Tests;

using Entities;
using Visitors;
using Xunit;

public class SellerTests
{
    [Fact]
    public void Seller_ProductsGetUpdatedPrices_AfterInflationChange()
    {
        var seller = new Seller(0.2m);
        seller.Products.Add(new Product("Bread", ProductType.Essential, 20m));
        seller.Taxes = 5m;
        var visitor = new PriceVisitor { CurrentInflation = 0.15m };

        seller.Accept(visitor);
        var expected = 20m * 1.2m * 1.15m + 5m;
        Assert.Equal(expected, seller.Products[0].CurrentPrice, precision: 2);
    }

    [Fact]
    public void Seller_LuxuryProductsGetHigherPrice()
    {
        var seller = new Seller(0.2m);
        seller.Products.Add(new Product("Perfume", ProductType.Luxury, 100m));
        seller.Taxes = 10m;
        var visitor = new PriceVisitor { CurrentInflation = 0.1m };

        seller.Accept(visitor);
        var expected = 100m * 1.2m * 1.1m + 10m;
        expected *= 1.2m;
        Assert.Equal(expected, seller.Products[0].CurrentPrice, precision: 2);
    }
}