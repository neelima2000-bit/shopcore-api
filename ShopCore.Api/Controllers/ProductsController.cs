using Microsoft.AspNetCore.Mvc;
using ShopCore.Api.Models;

namespace ShopCore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // "static" = one shared basket for the whole shop today.
    // Day 4 replaces this basket with a real database notebook.
    private static readonly List<Product> Products = new()
    {
        new Product { Id = 1, Name = "Pen", Price = 20 },
        new Product { Id = 2, Name = "Book", Price = 150 }
    };

    private static int _nextId = 3;

    // GET /api/products — show all
    [HttpGet]
    public ActionResult<List<Product>> GetAll()
    {
        return Ok(Products);
    }

    // GET /api/products/1 — show one
    [HttpGet("{id}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product is null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    // POST /api/products — add one
    [HttpPost]
    public ActionResult<Product> Create(Product input)
    {
        var product = new Product
        {
            Id = _nextId++,
            Name = input.Name,
            Price = input.Price
        };
        Products.Add(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // DELETE /api/products/1 — delete one
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product is null)
        {
            return NotFound();
        }
        Products.Remove(product);
        return NoContent();
    }
}