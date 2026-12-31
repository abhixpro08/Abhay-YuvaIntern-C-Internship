namespace StudentManagement;

public sealed class Student
{
    public int Id { get; }
    public string Name { get; private set; }
    public int Age { get; private set; }
    public string Course { get; private set; }

    public Student(int id, string name, int age, string course)
    {
        if (id <= 0) throw new ArgumentException("Student ID must be positive.");
        Id = id;
        Update(name, age, course);
    }

    public void Update(string name, int age, string course)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
        if (age < 16 || age > 100) throw new ArgumentOutOfRangeException(nameof(age), "Age must be between 16 and 100.");
        if (string.IsNullOrWhiteSpace(course)) throw new ArgumentException("Course is required.");
        Name = name.Trim();
        Age = age;
        Course = course.Trim();
    }

    public override string ToString() => $"{Id,-6} {Name,-22} {Age,-5} {Course}";
}
