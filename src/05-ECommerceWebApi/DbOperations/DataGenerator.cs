using ECommerceWebApi.Model;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWebApi.DbOperations;

public static class DataGenerator
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new ECommerceDbContext(serviceProvider.GetRequiredService<DbContextOptions<ECommerceDbContext>>());
        if (context.Products.Any())
            return;

        var cleaning = new Category { Title = "Cleaning" };
        var phones = new Category { Title = "Smart Phone" };
        var clothes = new Category { Title = "Clothes" };
        context.Categories.AddRange(cleaning, phones, clothes);

        context.Products.AddRange(
            new Product { Name = "iPhone 11 64 GB White", Category = phones, Price = 11999.99, PublishDate = new DateTime(2022, 08, 25) },
            new Product { Name = "Samsung S21 Ultra", Category = phones, Price = 21999.99, PublishDate = new DateTime(2022, 08, 23) });

        context.SaveChanges();
    }
}
