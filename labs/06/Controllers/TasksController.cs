using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiLab6.Models;
namespace WebApiLab6.Controllers;
[ApiController]
[Route("api/tasks")]
public sealed class TasksController : ControllerBase
{
    private static readonly List<TaskItem> Items = [
        new() { Id = 1, Title = "Изучить JWT", Description = "Настроить Bearer-аутентификацию", IsCompleted = true },
        new() { Id = 2, Title = "Добавить задачу", Description = "Проверить защищённый POST", IsCompleted = false },
        new() { Id = 3, Title = "Проверить claims", Description = "Получить имя пользователя из токена", IsCompleted = false }];
    private static int _nextId = 4;
    [HttpGet]
    public ActionResult<IEnumerable<TaskItem>> GetAll() => Ok(Items);
    [HttpGet("{id:int}")]
    public ActionResult<TaskItem> GetById(int id)
    {
        var item = Items.FirstOrDefault(task => task.Id == id);
        return item is null ? NotFound(new { message = "Задача не найдена." }) : Ok(item);
    }
    [Authorize]
    [HttpPost]
    public IActionResult Create(TaskItem item)
    {
        item.Id = _nextId++;
        Items.Add(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, new { task = item, createdBy = User.FindFirstValue("Name") ?? "unknown" });
    }
    [Authorize]
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var item = Items.FirstOrDefault(task => task.Id == id);
        if (item is null) return NotFound(new { message = "Задача не найдена." });
        Items.Remove(item);
        return Ok(new { message = "Задача удалена.", deletedBy = User.FindFirstValue("Name") ?? "unknown" });
    }
}
