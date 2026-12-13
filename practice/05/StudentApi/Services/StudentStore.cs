using StudentApi.Models;

namespace StudentApi.Services;

public class StudentStore
{
    private readonly object _sync = new();
    private readonly Dictionary<int, Student> _students = new()
    {
        [1] = new() { Id = 1, FullName = "Иван Иванов", Group = "SE-301", Course = 3, Email = "ivan@example.com" },
        [2] = new() { Id = 2, FullName = "Анна Петрова", Group = "SE-302", Course = 3, Email = "anna@example.com" },
        [3] = new() { Id = 3, FullName = "Максим Ким", Group = "SE-301", Course = 3, Email = "maxim@example.com" }
    };
    private int _nextId = 4;

    public IReadOnlyList<Student> GetAll()
    {
        lock (_sync) return _students.Values.OrderBy(s => s.Id).Select(Clone).ToArray();
    }

    public Student? Get(int id)
    {
        lock (_sync) return _students.TryGetValue(id, out var student) ? Clone(student) : null;
    }

    public Student Create(Student student)
    {
        lock (_sync)
        {
            var saved = Clone(student);
            saved.Id = _nextId++;
            _students.Add(saved.Id, saved);
            return Clone(saved);
        }
    }

    public Student? Update(int id, Student student)
    {
        lock (_sync)
        {
            if (!_students.ContainsKey(id)) return null;
            var saved = Clone(student);
            saved.Id = id;
            _students[id] = saved;
            return Clone(saved);
        }
    }

    public bool Delete(int id)
    {
        lock (_sync) return _students.Remove(id);
    }

    private static Student Clone(Student s) => new()
    {
        Id = s.Id, FullName = s.FullName, Group = s.Group, Course = s.Course, Email = s.Email
    };
}
