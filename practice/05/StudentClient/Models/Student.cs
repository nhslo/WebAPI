using System.ComponentModel.DataAnnotations;

namespace StudentClient.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите ФИО."), StringLength(120)]
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите группу."), StringLength(20)]
    [Display(Name = "Группа")]
    public string Group { get; set; } = string.Empty;

    [Range(1, 6, ErrorMessage = "Укажите курс от 1 до 6.")]
    [Display(Name = "Курс")]
    public int Course { get; set; }

    [Required(ErrorMessage = "Введите email."), EmailAddress(ErrorMessage = "Проверьте формат email."), StringLength(160)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
}
