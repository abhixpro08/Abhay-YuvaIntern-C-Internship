using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentManagement;

namespace StudentManagement.Tests;

[TestClass]
public class StudentServiceTests
{
    private string _log = null!;
    private StudentService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _log = Path.Combine(Path.GetTempPath(), $"students-{Guid.NewGuid():N}.log");
        _service = new StudentService(_log);
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (File.Exists(_log)) File.Delete(_log);
    }

    [TestMethod]
    public void Add_ValidStudent_CanBeRetrieved()
    {
        _service.Add(new Student(1, "Asha", 21, "C#"));
        Assert.AreEqual("Asha", _service.Get(1)?.Name);
    }

    [TestMethod]
    public void Add_DuplicateId_Throws()
    {
        _service.Add(new Student(1, "Asha", 21, "C#"));
        Assert.ThrowsException<InvalidOperationException>(() =>
            _service.Add(new Student(1, "Ravi", 22, "Java")));
    }

    [TestMethod]
    public void Student_InvalidAge_Throws()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Student(2, "Asha", 12, "C#"));
    }

    [TestMethod]
    public void Update_ChangesStudentDetails()
    {
        _service.Add(new Student(3, "Asha", 21, "C#"));
        _service.Update(3, "Asha Sharma", 22, "Dotnet");
        Assert.AreEqual("Dotnet", _service.Get(3)?.Course);
    }

    [TestMethod]
    public void Update_MissingId_Throws()
    {
        Assert.ThrowsException<KeyNotFoundException>(() => _service.Update(90, "X", 20, "C#"));
    }

    [TestMethod]
    public void Delete_ExistingStudent_ReturnsTrue()
    {
        _service.Add(new Student(4, "Ravi", 20, "C#"));
        Assert.IsTrue(_service.Delete(4));
        Assert.IsNull(_service.Get(4));
    }

    [TestMethod]
    public void Delete_MissingStudent_ReturnsFalse() => Assert.IsFalse(_service.Delete(99));

    [TestMethod]
    public void Add_WritesOperationLog()
    {
        _service.Add(new Student(5, "Meera", 23, "Testing"));
        Assert.IsTrue(File.ReadAllText(_log).Contains("CREATED student 5"));
    }
}
