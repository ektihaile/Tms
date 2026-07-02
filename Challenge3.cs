using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
public class TmsException : Exception
{
    public TmsException(string message) : base(message) { }

    public TmsException(string message, Exception inner)
        : base(message, inner) { }
}

public class CourseRegistrationException : TmsException
{
    public string StudentId { get; }
    public string CourseCode { get; }

    public CourseRegistrationException(string studentId, string courseCode)
        : base($"Cannot enroll student {studentId} in {courseCode}: course is full.")
    {
        StudentId = studentId;
        CourseCode = courseCode;
    }
}

public record BatchResult(
    IReadOnlyList<EnrollmentRecord> Successes,
    IReadOnlyList<string> Errors);

public class EnrollmentService
{
    public event EventHandler<EnrollmentRecord>? RegistrationCompleted;

    public async Task<BatchResult> EnrollBatchAsync(
        IEnumerable<Student> students,
        Course course)
    {
        
        var successes = new ConcurrentBag<EnrollmentRecord>();
        var errors = new ConcurrentBag<string>();

        var tasks = students.Select(async student =>
        {
            try
            {
                await Task.Delay(50);

                lock (course)
                {
                    if (course.Capacity <= 0)
                        throw new CourseRegistrationException(student.Id, course.Code);

                    course.Capacity--;
                }

                var record = new EnrollmentRecord(
                    student.Id,
                    course.Code,
                    DateTime.UtcNow);

                successes.Add(record);

                RegistrationCompleted?.Invoke(this, record);
            }
            catch (CourseRegistrationException ex)
            {
                errors.Add(ex.Message);
            }
        });

        await Task.WhenAll(tasks);

        return new BatchResult(
            successes.ToList(),
            errors.ToList());
    }
}


