using ECommerceWebApi.DbOperations;
using ECommerceWebApi.Model;

namespace ECommerceWebApi.ProductOperations.CreateProduct;

public class CreateProductCommand(ECommerceDbContext dbContext)
{
    public CreateProductModel Model { get; set; }

    public int Handle()
    {
        if (dbContext.Products.Any(x => x.Name == Model.Name))
            throw new InvalidOperationException("Product already exists.");

        var category = dbContext.Categories.SingleOrDefault(c => c.Id == Model.CategoryId)
            ?? throw new InvalidOperationException("Category not found.");

        var product = new Product
        {
            Name = Model.Name,
            Price = Model.Price,
            PublishDate = Model.PublishDate,
            Category = category,
        };

        dbContext.Products.Add(product);
        dbContext.SaveChanges();
        return product.Id;
    }
}

public class CreateProductModel
{
    public string Name { get; set; }
    public int CategoryId { get; set; }
    public double Price { get; set; }
    public DateTime PublishDate { get; set; }
}
