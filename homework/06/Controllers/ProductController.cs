using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiHome6.Models;
namespace WebApiHome6.Controllers;
[ApiController]
[Route("api/product")]
public sealed class ProductController(IConfiguration configuration) : ControllerBase
{
    private static readonly Product[] Products = [
        new() { Id = 1, Name = "Ноутбук", Price = 350000m },
        new() { Id = 2, Name = "Мышь", Price = 8000m },
        new() { Id = 3, Name = "Клавиатура", Price = 15000m }];
    [HttpGet]
    public IActionResult GetAll([FromHeader(Name = "X-Api-Key")] string? apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey) || !string.Equals(apiKey, configuration["ApiKey"], StringComparison.Ordinal))
            return Unauthorized(new { message = "Необходим корректный API key в заголовке X-Api-Key." });
        return Ok(Products);
    }
    [Authorize]
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var product = Products.FirstOrDefault(item => item.Id == id);
        return product is null ? NotFound(new { message = "Товар не найден." }) : Ok(product);
    }
}
