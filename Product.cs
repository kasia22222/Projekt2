namespace Entities;

using Interfaces;

public enum ProductType
{
    Essential,
    Luxury
}

public class Product : IElement
{
    public string Name { get; set; }
    public ProductType Type { get; set; }
    public decimal ProductionCost { get; set; }
    public decimal CurrentPrice { get; set; }
    // Typical/average market price used to decide whether a product is priced reasonably
    public decimal AveragePrice { get; set; }

    public Product(string name, ProductType type, decimal productionCost)
    {
        Name = name;
        Type = type;
        ProductionCost = productionCost;
        CurrentPrice = productionCost;
        AveragePrice = productionCost;
    }

    public void Accept(IVisitor visitor)
    {
        visitor.VisitProduct(this);
    }
}