using Microsoft.AspNetCore.Mvc;
using StudentClient.Models;
using StudentClient.Services;

namespace StudentClient.Controllers;

public class StudentController(IStudentApiService studentApi, IWebHostEnvironment environment) : Controller
{
    public async Task<IActionResult> Index()
    {
        try { return View(await studentApi.GetAllAsync()); }
        catch (StudentApiException ex) { ViewBag.ErrorMessage = ex.Message; return View(Array.Empty<Student>()); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null or <= 0) { ViewBag.ErrorMessage = "Укажите положительный ID студента."; return View(model: null); }
        try
        {
            var student = await studentApi.GetByIdAsync(id.Value);
            if (student is null) ViewBag.ErrorMessage = "Студент с указанным ID не найден.";
            return View(student);
        }
        catch (StudentApiException ex) { ViewBag.ErrorMessage = ex.Message; return View(model: null); }
    }

    [HttpGet]
    public IActionResult Create() => View(new Student());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        if (!ModelState.IsValid) return View(student);
        try
        {
            var created = await studentApi.CreateAsync(student);
            TempData["SuccessMessage"] = $"Студент «{created.FullName}» добавлен (ID {created.Id}).";
            return RedirectToAction(nameof(Index));
        }
        catch (StudentApiException ex) { ModelState.AddModelError(string.Empty, ex.Message); return View(student); }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var student = await studentApi.GetByIdAsync(id);
            if (student is null) return NotFound();
            return View(student);
        }
        catch (StudentApiException ex) { TempData["ErrorMessage"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id) return BadRequest();
        if (!ModelState.IsValid) return View(student);
        try
        {
            await studentApi.UpdateAsync(student);
            TempData["SuccessMessage"] = $"Данные студента «{student.FullName}» обновлены.";
            return RedirectToAction(nameof(Index));
        }
        catch (StudentApiException ex) { ModelState.AddModelError(string.Empty, ex.Message); return View(student); }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var student = await studentApi.GetByIdAsync(id);
            if (student is null) return NotFound();
            return View(student);
        }
        catch (StudentApiException ex) { TempData["ErrorMessage"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try { await studentApi.DeleteAsync(id); TempData["SuccessMessage"] = $"Студент с ID {id} удалён."; }
        catch (StudentApiException ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> TestBadRequest()
    {
        if (!environment.IsDevelopment()) return NotFound();
        try { await studentApi.TriggerBadRequestAsync(); }
        catch (StudentApiException ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> TestServerError()
    {
        if (!environment.IsDevelopment()) return NotFound();
        try { await studentApi.TriggerServerErrorAsync(); }
        catch (StudentApiException ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
