namespace StudentManagement;

public sealed class StudentService
{
    private readonly Dictionary<int, Student> _students = new();
    private readonly string _logPath;

    public StudentService(string? logPath = null) =>
        _logPath = logPath ?? Path.Combine(AppContext.BaseDirectory, "student-operations.log");

    public void Add(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);
        if (_students.ContainsKey(student.Id)) throw new InvalidOperationException("Student ID already exists.");
        _students.Add(student.Id, student);
        Log($"CREATED student {student.Id}");
    }

    public Student? Get(int id) => _students.GetValueOrDefault(id);

    public IReadOnlyCollection<Student> GetAll() =>
        _students.Values.OrderBy(s => s.Id).ToArray();

    public void Update(int id, string name, int age, string course)
    {
        if (!_students.TryGetValue(id, out var student)) throw new KeyNotFoundException("Student not found.");
        student.Update(name, age, course);
        Log($"UPDATED student {id}");
    }

    public bool Delete(int id)
    {
        bool removed = _students.Remove(id);
        if (removed) Log($"DELETED student {id}");
        return removed;
    }

    private void Log(string message)
    {
        try { File.AppendAllText(_logPath, $"{DateTime.UtcNow:O} {message}{Environment.NewLine}"); }
        catch (IOException) { /* Logging failure must not crash core CRUD operation. */ }
        catch (UnauthorizedAccessException) { /* Application remains usable if log folder is read-only. */ }
    }
}
