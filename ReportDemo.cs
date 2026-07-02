using System;
using System.Collections.Generic;
using System.Linq;

public class ReportDemo
{
    public record EnrollmentRecord(string StudentId, string CourseCode, DateTime
EnrolledAt);
    public static void Run()
    {
        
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
    .Where(x =>
        x.Student.Age >= 20 &&
        x.Student.GPA >= 3.0m &&
        x.Count >= 2)
    .Select(x => new
    {
        x.Student.Name,
        x.Student.GPA,
        EnrollmentCount = x.Count
    })
    .GroupBy(x =>
        x.GPA >= 3.8m ? "High Honors" :
        x.GPA >= 3.5m ? "Honors" :
        "Dean's List")
    .Select(g => new
    {
        Band = g.Key,
        Students = g.OrderByDescending(s => s.GPA).ToList()
    })
    .OrderBy(g => g.Band)
    .ToList();}
}