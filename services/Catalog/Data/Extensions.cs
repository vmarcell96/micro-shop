namespace Catalog.Data;

public static class Extensions
{
    public static void UseMigration(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredKeyedService<ProductDbContext>(null);

        // in case the db container is not up yet, and this throws, aspire will retry
        context.Database.Migrate();
        DataSeeder.Seed(context);
    }
}
