namespace Basket.Endpoints;

public static class BasketEndpoints
{
    public static IEndpointRouteBuilder MapBasketEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("basket");

        group
            .MapGet(
                "/{userName}",
                async (string userName, BasketService service) =>
                {
                    var basket = await service.GetBasket(userName);

                    if (basket is null)
                    {
                        return Results.NotFound();
                    }

                    return Results.Ok(basket);
                }
            )
            .WithName("GetBasket")
            .Produces<ShoppingBasket>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization();;

        group
            .MapPost(
                "/",
                async (ShoppingBasket basket, BasketService service) =>
                {
                    await service.UpdateBasket(basket);
                    return Results.Created("GetBasket", basket);
                }
            )
            .WithName("UpdateBasket")
            .Produces<ShoppingBasket>(StatusCodes.Status201Created)
            .RequireAuthorization();;

        group
            .MapDelete(
                "/{userName}",
                async (string userName, BasketService service) =>
                {
                    await service.DeleteBasket(userName);
                    return Results.NoContent();
                }
            )
            .WithName("DeleteBasket")
            .Produces<ShoppingBasket>(StatusCodes.Status204NoContent)
            .RequireAuthorization();;
        ;

        return app;
    }
}
