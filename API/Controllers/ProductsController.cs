using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(StoreContext context) : ControllerBase
{
    private readonly StoreContext _context = context;

  [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }
  [HttpGet("{id:int}")]
  public async Task<ActionResult<Product>> GetProduct(int id)
  {
    var product =  await _context.Products.FindAsync(id);
    if (product == null) return NotFound();
    return product;
  }

  [HttpPost]
  public async Task<ActionResult<Product>> CreatProduct(Product product)
  {
    _context.Add(product);

    await _context.SaveChangesAsync();

    return product;
  }

  [HttpPut]

  public async Task<ActionResult> UpdateProduct(int id, Product product)
  {
    if (id != product.Id) return BadRequest();

    _context.Entry(product).State = EntityState.Modified;

    await _context.SaveChangesAsync();

    return NoContent();
  }

  [HttpDelete("{id:int}")]
  
  public async Task<ActionResult> DeleteProduct(int id)
  {
    var product = await _context.Products.FindAsync(id);
    if (product == null) return NotFound();

    _context.Remove(product);

    await _context.SaveChangesAsync();

    return NoContent();
  }

}
