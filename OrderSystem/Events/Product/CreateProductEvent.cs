using OrderSystem.Models;

namespace OrderSystem.Events.Product;

public record CreateProductEvent(
    string ProductId, 
    string Name,
    decimal Price,
    string? Description,
    string CategoryId,
    string? Image,
    int Stock
);