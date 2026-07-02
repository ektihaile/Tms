// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Concurrent;

try
{
    // 1. Archiving a course zeroes its capacity
    var course = new Course
    {
        Code = "CS-101",
        Title = "C# Basics",
        Capacity = 10
    };

    

    if (course.Capacity != 0)
        Console.WriteLine("FAIL: Capacity must drop to 0 when archived.");
    else
        Console.WriteLine("PASS: Archived course has zero capacity.");

    // 2. Empty name is rejected at construction
    try
    {
        var bad = new Student("STU-00", "");
        Console.WriteLine("FAIL: Empty name should have thrown ArgumentException.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("PASS: Empty name correctly rejected.");
    }

    // 3. Valid student constructs without error
    var student = new Student("STU-99", "Abeba");
    Console.WriteLine("PASS: Valid student created.");

    // 4. Score above 100 is rejected
    try
    {
        var badGrade = new GradeRecord("CS-101", 150m, DateTime.UtcNow);
        Console.WriteLine("FAIL: Score above 100 should have thrown.");
    }
    catch (ArgumentOutOfRangeException)
    {
        Console.WriteLine("PASS: Invalid score correctly rejected.");
    }

    // 5. Value equality
    var grade1 = new GradeRecord("CS-101", 95.5m, DateTime.UnixEpoch);
    var grade2 = new GradeRecord("CS-101", 95.5m, DateTime.UnixEpoch);

    if (grade1 != grade2)
        Console.WriteLine("FAIL: Struct records should be equal by value.");
    else
        Console.WriteLine("PASS: Value equality confirmed.");

    Console.WriteLine("\nChallenge 1: ALL CHECKS PASSED");
}
catch (Exception ex)
{
    Console.WriteLine($"Challenge 1: UNEXPECTED FAILURE — {ex.Message}");
}




try
{
    var course = new Course
    {
        Code = "CS-101",
        Title = "C# Basics",
        Capacity = 10
    };

    course.Status = CourseStatus.Archived;

    var records = new List<EnrollmentRecord>
    {
        new("S1", "CS1", DateTime.UtcNow),
        new("S1", "CS2", DateTime.UtcNow),
        new("S2", "CS1", DateTime.UtcNow),
        new("S3", "CS1", DateTime.UtcNow),
        new("S3", "CS2", DateTime.UtcNow),
        new("S4", "CS1", DateTime.UtcNow),
        new("S4", "CS2", DateTime.UtcNow)
    };

    var testStudents = new List<Student>
    {
        new Student("S1", "Abeba") { Age = 22, GPA = 3.9m },
        new Student("S2", "Kidane") { Age = 21, GPA = 2.4m },
        new Student("S3", "Dawit") { Age = 19, GPA = 3.7m },
        new Student("S4", "Sara") { Age = 23, GPA = 3.6m }
    };

    var report = testStudents
        .Select(s => new
        {
            Student = s,
            Count = records.Count(r => r.StudentId == s.Id)
        })
        .Where(x => x.Student.Age >= 20 &&
                    x.Student.GPA >= 3.0m &&
                    x.Count >= 2)
        .Select(x => new
        {
            x.Student.Name,
            x.Student.GPA,
            EnrollmentCount = x.Count
        })
        .GroupBy(x => x.GPA >= 3.8m
            ? "High Honors"
            : x.GPA >= 3.5m
                ? "Honors"
                : "Dean's List")
        .OrderBy(g => g.Key)
        .Select(g => new
        {
            Band = g.Key,
            Students = g.OrderByDescending(s => s.GPA).ToList()
        })
        .ToList();

    foreach (var group in report)
    {
        Console.WriteLine($"--- {group.Band} ---");

        foreach (var student in group.Students)
        {
            Console.WriteLine($"{student.Name} | GPA: {student.GPA} | Courses: {student.EnrollmentCount}");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}




try
{
    var service = new EnrollmentService();

    service.RegistrationCompleted += (sender, record) =>
        Console.WriteLine($"[AUDIT] {record.StudentId} enrolled in {record.CourseCode}");

    var students = new List<Student>
    {
        new Student("S1", "Abeba"),
        new Student("S2", "Kidane"),
        new Student("S3", "Sara")
    };

    var course = new Course
    {
        Code = "CS-101",
        Title = "C# Basics",
        Capacity = 2
    };

    var result = await service.EnrollBatchAsync(students, course);

    Console.WriteLine($"Success: {result.Successes.Count}");
    Console.WriteLine($"Failed: {result.Errors.Count}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}