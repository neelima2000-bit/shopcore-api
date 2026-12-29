using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopCore.Api.Data;
using ShopCore.Api.Dtos;
using ShopCore.Api.Models;

namespace ShopCore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(AppDbContext db) : ControllerBase
{
    // GET /api/products?page=1&pageSize=2 — one page at a time
    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50;

        var products = await db.Products
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(products.Select(p => new ProductResponse(p.Id, p.Name, p.Price)).ToList());
    }

    // GET /api/products/1 — show one
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }
        return Ok(new ProductResponse(product.Id, product.Name, product.Price));
    }

    // POST /api/products — form is checked before this runs
   [Authorize] [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(CreateProductRequest input)
    {
        var product = new Product { Name = input.Name.Trim(), Price = input.Price };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var response = new ProductResponse(product.Id, product.Name, product.Price);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, response);
    }

    // DELETE /api/products/1 — delete one
    [Authorize][HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return NoContent();
    }
}