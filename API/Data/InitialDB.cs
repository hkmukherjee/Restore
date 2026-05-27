using Microsoft.EntityFrameworkCore;
using Restore.API.Data.SeedData;

namespace Restore.API.Data;

public class DBInitializer()
{
    public static void InitDb(WebApplication app)
    {
        var scope = app.Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<StoreContext>();

        context.Database.Migrate();

        SeedData(context);
    }

    private static void SeedData(StoreContext context)
    {
        if(!context.Products.Any())
        {
           var products = ProductSeed.GetInitialProducts();
           context.Products.AddRange(products);
           context.SaveChanges();
        }
    }
}