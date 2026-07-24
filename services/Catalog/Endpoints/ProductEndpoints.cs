namespace Catalog.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products");

        group
            .MapGet(
                "/",
                async (ProductService service) => Results.Ok(await service.GetProductsAsync())
            )
            .WithName("GetAllProducts")
            .Produces<List<Product>>(StatusCodes.Status200OK);

        group
            .MapGet(
                "/{id:int}",
                async (int id, ProductService service) =>
                {
                    var product = await service.GetProductByIdAsync(id);
                    return product is null ? Results.NotFound() : Results.Ok(product);
                }
            )
            .WithName("GetProductById")
            .Produces<Product>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group
            .MapPost(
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
            )
            .WithName("CreateProduct")
            .Produces<Product>(StatusCodes.Status201Created);

        group
            .MapPut(
                "/{id:int}",
                async (int id, Product inputProduct, ProductService service) =>
                {
                    var updatedProduct = await service.GetProductByIdAsync(id);
                    if (updatedProduct is null)
                        return Results.NotFound();

                    await service.UpdateProductAsync(updatedProduct, inputProduct);
                    return Results.NoContent();
                }
            )
            .WithName("UpdateProduct")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status204NoContent);

        group
            .MapDelete(
                "/{id:int}",
                async (int id, ProductService service) =>
                {
                    var deleted = await service.DeleteProductAsync(id);
                    return deleted ? Results.NoContent() : Results.NotFound();
                }
            )
            .WithName("DeleteProduct")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status204NoContent);

        return app;
    }
}
