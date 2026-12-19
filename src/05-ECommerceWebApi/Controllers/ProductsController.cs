using ECommerceWebApi.DbOperations;
using ECommerceWebApi.ProductOperations.CreateProduct;
using ECommerceWebApi.ProductOperations.GetProducts;
using ECommerceWebApi.ProductOperations.GetProductsQueryDetail;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceWebApi.Controllers;

[ApiController]
[Route("products")]
public class ProductsController(ECommerceDbContext context) : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts() => Ok(new GetProductsQuery(context).Handle());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        try
        {
            return Ok(new GetProductQueryDetail(context) { ProductId = id }.Handle());
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateProductModel model)
    {
        try
        {
            var id = new CreateProductCommand(context) { Model = model }.Handle();
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
