using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services;

public class StudentStore
{
    private readonly List<Student> _students = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public IReadOnlyList<Student> GetAll()
    {
        lock (_lock) return _students.ToList();
    }

    public void Add(Student student)
    {
        lock (_lock)
        {
            student.StudentId = _nextId++;
            _students.Add(student);
        }
    }
}