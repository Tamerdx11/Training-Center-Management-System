namespace TCMS.Domain.Entities;

public class Course : BaseEntity<int>
{
    public string Name { get; set; } = default!;
    public string Duration { get; set; } = default!;
    public string Description { get; set; } = default!;

    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Instructor> Instructors { get; set; } = [];
}
