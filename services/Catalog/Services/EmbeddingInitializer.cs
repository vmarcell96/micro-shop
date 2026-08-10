using System.Text;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

namespace Catalog.Services;

public class EmbeddingInitializer(
    ProductDbContext dbContext,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    VectorStoreCollection<int, ProductVector> productVectorCollection
)
{
    public async Task RunAsync()
    {
        if (!await productVectorCollection.CollectionExistsAsync())
        {
            await InitEmbeddingsAsync();
        }
    }

    private async Task InitEmbeddingsAsync()
    {
        await productVectorCollection.EnsureCollectionExistsAsync();

        var products = await dbContext.Products.ToListAsync();

        foreach (var product in products)
        {
            var productInfo =
                $"[{product.Name}] is a product that costs [{product.Price}] and is described as [{product.Description}]";

            var embedding = await embeddingGenerator.GenerateAsync(productInfo);

            var productVector = new ProductVector
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Vector = embedding.Vector,
            };

            await productVectorCollection.UpsertAsync(productVector);
        }
    }
}
