using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

namespace Catalog.Services;

public class ProductAIService(
    ProductDbContext dbContext,
    IChatClient chatClient,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    VectorStoreCollection<int, ProductVector> productVectorCollection
)
{
    public async Task<string> SupportAsync(string query)
    {
        var systemPrompt = """
            You are a useful assistant.
            You always reply with a short and funny message.
            If you do not know an answer, you say 'I don't know that.'
            You only answer questions related to outdoor camping products.
            For any other type of questions, explain to the user that you only answer outdoor camping products questions.
            At the end, Offer one of our products: Hiking Poles-$24, Outdoor Rain Jacket-$12, Outdoor Backpack-$32, Camping Tent-$22
            Do not store memory of the chat conversation.
            """;

        var chatHistory = new List<ChatMessage>
        {
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, query),
        };

        var resultPrompt = await chatClient.GetResponseAsync(chatHistory);

        return resultPrompt.Text;
    }

    public async Task<IEnumerable<Product>> SearchProductsAsync(string query)
    {
        var queryEmbeddingResult = await embeddingGenerator.GenerateAsync([query]);

        var queryEmbedding = queryEmbeddingResult[0].Vector;

        var results = productVectorCollection.SearchAsync(
            queryEmbedding,
            top: 1,
            options: new VectorSearchOptions<ProductVector>
            {
                VectorProperty = product => product.Vector,
            }
        );

        List<Product> products = [];

        await foreach (var resultItem in results)
        {
            var product = resultItem.Record;

            products.Add(
                new Product
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                }
            );
        }

        return products;
    }
}
