namespace Basket.Models;

public class ShoppingBasketItem
{
    public int Quantity { get; set; }
    public string Color { get; set; } = null!;
    public int ProductId { get; set; }

    // will come from Catalog module
    public decimal Price { get; set; }
    public string ProductName { get; set; } = null!;
}
