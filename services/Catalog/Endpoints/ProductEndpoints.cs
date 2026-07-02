namespace Catalog.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products");

        group.MapGet(
            "/",
            async (ProductService service) => Results.Ok(await service.GetProductsAsync())
        );

        group.MapGet(
            "/{id:int}",
            async (int id, ProductService service) =>
            {
                var product = await service.GetProductByIdAsync(id);
                return product is null ? Results.NotFound() : Results.Ok(product);
            }
        );

        group.MapPost(
            "/",
            async (Product product, ProductService service) =>
            {
                var res = await service.CreateProductAsync(product);
                if (!res)
                {
                    return Results.BadRequest($"Product already exists with id:{product.Id}");
                }
                return Results.Created($"/products/{product.Id}", product);
            }
        );

        group.MapPut(
            "/{id:int}",
            async (int id, Product product, ProductService service) =>
            {
                product.Id = id;
                var updated = await service.UpdateProductAsync(product);
                return updated ? Results.NoContent() : Results.NotFound();
            }
        );

        group.MapDelete(
            "/{id:int}",
            async (int id, ProductService service) =>
            {
                var deleted = await service.DeleteProductAsync(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
        );

        return app;
    }
}
