using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models;

public class Student
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Group { get; set; } = string.Empty;

    [Range(1, 6)]
    public int Course { get; set; }

    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;
}
