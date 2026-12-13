using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;
using StudentApi.Services;

namespace StudentApi.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController(StudentStore store, IWebHostEnvironment environment, ILogger<StudentsController> logger) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Student>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Student>> GetAll()
    {
        logger.LogInformation("GET all students");
        return Ok(store.GetAll());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Student> GetById(int id)
    {
        var student = store.Get(id);
        if (student is null)
        {
            logger.LogWarning("Student {StudentId} was not found", id);
            return NotFound(new ProblemDetails { Title = "Student not found", Detail = $"Student with ID {id} was not found." });
        }
        logger.LogInformation("GET student {StudentId}", id);
        return Ok(student);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Student), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Student> Create(Student student)
    {
        var created = store.Create(student);
        logger.LogInformation("POST created student {StudentId}", created.Id);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Student> Update(int id, Student student)
    {
        var updated = store.Update(id, student);
        if (updated is null)
        {
            logger.LogWarning("Cannot update missing student {StudentId}", id);
            return NotFound(new ProblemDetails { Title = "Student not found", Detail = $"Student with ID {id} was not found." });
        }
        logger.LogInformation("PUT updated student {StudentId}", id);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        if (!store.Delete(id))
        {
            logger.LogWarning("Cannot delete missing student {StudentId}", id);
            return NotFound(new ProblemDetails { Title = "Student not found", Detail = $"Student with ID {id} was not found." });
        }
        logger.LogInformation("DELETE student {StudentId}", id);
        return NoContent();
    }

    [HttpGet("diagnostics/server-error")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult SimulateServerError()
    {
        if (!environment.IsDevelopment()) return NotFound();
        logger.LogWarning("Returning the intentional development-only HTTP 500 test response");
        return StatusCode(StatusCodes.Status500InternalServerError,
            new ProblemDetails { Title = "Simulated server error", Detail = "Development test endpoint for StudentClient error handling." });
    }
}
