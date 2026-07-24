namespace Basket.Models;

public class ShoppingBasket
{
    public string UserName { get; set; } = null!;
    public List<ShoppingBasketItem> Items { get; set; } = [];
    public decimal TotalPrice => Items.Sum(x => x.Price * x.Quantity);
}
