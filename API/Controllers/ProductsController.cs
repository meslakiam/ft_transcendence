using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductRepository repo) : ControllerBase
{
  [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return Ok(await repo.GetProductsAsync());
    }
  [HttpGet("{id:int}")]
  public async Task<ActionResult<Product>> GetProduct(int id)
  {
    var product =  await repo.GetProductByIdAsync(id);
    if (product == null) return NotFound();
    return product;
  }

  [HttpPost]
  public async Task<ActionResult<Product>> CreatProduct(Product product)
  {
    repo.AddProduct(product);

    if (await repo.SaveChangesAsync())
    {
      return CreatedAtAction("GetProduct", new { id = product.Id }, product);
    }

    return BadRequest("Failed to create product");
  }

  [HttpPut]

  public async Task<ActionResult> UpdateProduct(int id, Product product)
  {
    if (id != product.Id || !ProductExists(id)) return BadRequest();

    repo.UpdateProduct(product);

    if (await repo.SaveChangesAsync())
    {
      return NoContent();
    }

    return BadRequest("Failed to update product");
  }

  [HttpDelete("{id:int}")]

  public async Task<ActionResult> DeleteProduct(int id)
  {
    var product = repo.GetProductByIdAsync(id).Result;
    if (product == null) return NotFound();

    repo.DeleteProduct(product);

    if (await repo.SaveChangesAsync())
    {
      return NoContent();
    }

    return BadRequest("Failed to delete product");
  }

  private bool ProductExists(int id)
  {
    return repo.ProductExists(id);
  }

}
