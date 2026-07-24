using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.Services;

public class BasketService(IDistributedCache cache, CatalogApiClient catalogApiClient)
{
    public async Task<Models.ShoppingBasket?> GetBasket(string userName)
    {
        try
        {
            var basket = await cache.GetStringAsync(userName);
            return string.IsNullOrEmpty(basket)
                ? null
                : JsonSerializer.Deserialize<ShoppingBasket>(basket);
        }
        catch (Exception)
        {
            //TODO: logging
            throw;
        }
    }

    public async Task UpdateBasket(Models.ShoppingBasket basket)
    {
        try
        {
            // update to lates product information from catalog project
            foreach (var item in basket.Items)
            {
                var product = await catalogApiClient.GetProductById(item.ProductId);

                item.Price = product.Price;
                item.ProductName = product.Name;
            }
            // if does not exist it gets created
            await cache.SetStringAsync(basket.UserName, JsonSerializer.Serialize(basket));
        }
        catch (Exception)
        {
            //TODO: logging
            throw;
        }
    }

    public async Task DeleteBasket(string userName)
    {
        try
        {
            await cache.RemoveAsync(userName);
        }
        catch (Exception)
        {
            //TODO: logging
            throw;
        }
    }
}
