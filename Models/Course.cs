public class Course
{
    public required string Code { get; init; }
    public required string Title { get; init; }

    public int Capacity { get; set; }

    private CourseStatus _status;

    public CourseStatus Status
    {
        get => _status;
        set
        {
            _status = value;

            if (_status == CourseStatus.Archived)
            {
                Capacity = 0;
            }
        }
    }
}