namespace Entities;

public record Transaction
(
    Buyer Buyer,
    Seller Seller,
    Product Product,
    decimal Price,
    int Turn
);
