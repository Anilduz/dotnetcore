using ECommerceWebApi.DbOperations;

namespace ECommerceWebApi.ProductOperations.GetProducts;

public class GetProductsQuery(ECommerceDbContext dbContext)
{
    public List<ProductsViewModel> Handle() =>
        dbContext.Products
            .OrderBy(p => p.Id)
            .Select(p => new ProductsViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                PublishDate = p.PublishDate.ToString("dd/MM/yyyy"),
                Category = p.Category.Title,
            })
            .ToList();
}

public class ProductsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public string PublishDate { get; set; }
}
