namespace TCMS.Domain.Entities;

public class Student : BaseEntity<Guid>
{
    public string FName { get; set; } = default!;
    public string LName { get; set; } = default!;
    public int Age { get; set; }
    public Gender Gender { get; set; }
    public string Address { get; set; } = default!;
    public ICollection<Course> Courses { get; set; } = [];
}
