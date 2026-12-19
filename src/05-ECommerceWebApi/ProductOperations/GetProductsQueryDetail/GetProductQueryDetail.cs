using ECommerceWebApi.DbOperations;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWebApi.ProductOperations.GetProductsQueryDetail;

public class GetProductQueryDetail(ECommerceDbContext dbContext)
{
    public int ProductId { get; set; }

    public ProductDetailViewModel Handle()
    {
        var product = dbContext.Products.Include(p => p.Category).SingleOrDefault(p => p.Id == ProductId)
            ?? throw new KeyNotFoundException("Product not found.");

        return new ProductDetailViewModel
        {
            Name = product.Name,
            Price = product.Price,
            PublishDate = product.PublishDate.ToString("dd/MM/yyyy"),
            Category = product.Category.Title,
        };
    }
}

public class ProductDetailViewModel
{
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public string PublishDate { get; set; }
}
