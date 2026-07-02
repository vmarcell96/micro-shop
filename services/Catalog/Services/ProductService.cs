namespace Catalog.Services;

public class ProductService(ProductDbContext dbContext)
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

    public async Task<bool> UpdateProductAsync(Product product)
    {
        var existingProduct = await dbContext.Products.FindAsync(product.Id);
        if (existingProduct is null)
        {
            return false;
        }

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.ImageUrl = product.ImageUrl;

        await dbContext.SaveChangesAsync();
        return true;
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
}
