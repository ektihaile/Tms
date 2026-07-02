
public class Student
{
    private readonly List<GradeRecord> _grades = new();

    public string Id { get; }
    public string Name { get; }

    public decimal GPA { get; set; }
    public int Age { get; set; }

    public IReadOnlyList<GradeRecord> Grades => _grades.AsReadOnly();

    public Student(string id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.");

        Id = id;
        Name = name;
    }

    public void AddGrade(GradeRecord grade)
    {
        _grades.Add(grade);
    }
}

public record EnrollmentRecord(string StudentId, string CourseCode, DateTime EnrolledAt);