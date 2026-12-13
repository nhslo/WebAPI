using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiPrac6.Models;
namespace WebApiPrac6.Controllers;
[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private static readonly List<Product> Items = [
        new() { Id = 1, Name = "Ноутбук", Price = 350000m, Category = "Электроника" },
        new() { Id = 2, Name = "Мышь", Price = 8000m, Category = "Аксессуары" },
        new() { Id = 3, Name = "Клавиатура", Price = 15000m, Category = "Аксессуары" }];
    private static int _nextId = 4;
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(Items);
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = Items.FirstOrDefault(item => item.Id == id);
        return product is null ? NotFound(new { message = "Товар не найден." }) : Ok(product);
    }
    [Authorize]
    [HttpPost]
    public IActionResult Create(Product product)
    {
        product.Id = _nextId++;
        Items.Add(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, new { product, createdBy = User.FindFirstValue("Name") ?? "unknown" });
    }
    [Authorize]
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var product = Items.FirstOrDefault(item => item.Id == id);
        if (product is null) return NotFound(new { message = "Товар не найден." });
        Items.Remove(product);
        return Ok(new { message = "Товар удалён.", deletedBy = User.FindFirstValue("Name") ?? "unknown" });
    }
}
