using StudentClient.Models;

namespace StudentClient.Services;

public interface IStudentApiService
{
    Task<IReadOnlyList<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<Student> CreateAsync(Student student);
    Task UpdateAsync(Student student);
    Task DeleteAsync(int id);
    Task TriggerBadRequestAsync();
    Task TriggerServerErrorAsync();
}
