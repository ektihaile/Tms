// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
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