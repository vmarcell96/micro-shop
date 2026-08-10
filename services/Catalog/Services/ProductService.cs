using MassTransit;
using ServiceDefaults.Messaging.Events;

namespace Catalog.Services;

public class ProductService(ProductDbContext dbContext, IBus bus)
{
    public async Task<bool> CreateProductAsync(Product product)
    {
        var doesExist = dbContext.Products.Any(p => p.Id == product.Id);

        if (doesExist)
        {
            return false;
        }

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();

        return true;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        return await dbContext.Products.AsNoTracking().ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await dbContext.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task UpdateProductAsync(Product updatedProduct, Product inputProduct)
    {
        try
        {
            // update product with new values
            updatedProduct.Name = inputProduct.Name;
            updatedProduct.Description = inputProduct.Description;
            updatedProduct.ImageUrl = inputProduct.ImageUrl;
            updatedProduct.Price = inputProduct.Price;

            dbContext.Products.Update(updatedProduct);
            await dbContext.SaveChangesAsync();

            // if price has changed, raise ProductPriceChanged integration event
            if (updatedProduct.Price != inputProduct.Price)
            {
                // Publish product price changed integration event for update basket prices
                var integrationEvent = new ProductPriceChangedIntegrationEvent
                {
                    ProductId = updatedProduct.Id, // Id only comes from db entity
                    Name = inputProduct.Name,
                    Description = inputProduct.Description,
                    Price = inputProduct.Price, //set updated product price
                    ImageUrl = inputProduct.ImageUrl,
                };
                await bus.Publish(integrationEvent);
            }
        }
        catch (System.Exception)
        {
            // TODO
        }
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await dbContext.Products.FindAsync(id);
        if (product is null)
        {
            return false;
        }

        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Product>> SearchProductsAsync(string query)
    {
        return await dbContext.Products.Where(p => p.Name.Contains(query)).ToListAsync();
    }
}
