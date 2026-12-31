namespace StudentManagement;

internal static class Program
{
    private static readonly StudentService Service = new();

    private static void Main()
    {
        Console.WriteLine("STUDENT MANAGEMENT SYSTEM");
        while (true)
        {
            Console.WriteLine("\n1 Add  2 View all  3 Find  4 Update  5 Delete  0 Exit");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine()?.Trim();
            try
            {
                switch (choice)
                {
                    case "1": Add(); break;
                    case "2":
                        foreach (var s in Service.GetAll()) Console.WriteLine(s);
                        if (Service.GetAll().Count == 0) Console.WriteLine("No records.");
                        break;
                    case "3":
                        var found = Service.Get(ReadInt("Student ID: "));
                        Console.WriteLine(found?.ToString() ?? "Student not found.");
                        break;
                    case "4":
                        int updateId = ReadInt("Student ID: ");
                        Service.Update(updateId, ReadText("Name: "), ReadInt("Age: "), ReadText("Course: "));
                        Console.WriteLine("Record updated.");
                        break;
                    case "5":
                        Console.WriteLine(Service.Delete(ReadInt("Student ID: ")) ? "Record deleted." : "Student not found.");
                        break;
                    case "0": return;
                    default: Console.WriteLine("Choose a valid menu option."); break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            { Console.WriteLine($"Error: {ex.Message}"); }
        }
    }

    private static void Add() =>
        Service.Add(new Student(ReadInt("Student ID: "), ReadText("Name: "), ReadInt("Age: "), ReadText("Course: ")));

    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        if (!int.TryParse(Console.ReadLine(), out int value)) throw new ArgumentException("Please enter a valid number.");
        return value;
    }

    private static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }
}
