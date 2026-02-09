namespace TCMS.Domain.Entities;

public class Instructor : BaseEntity<Guid>
{
    public string Name { get; set; } = default!;
    public short Age { get; set; }
    public Gender Gender { get; set; }
    public string Address { get; set; } = default!;
    public decimal Salary { get; set; }

    public ICollection<Course> Courses { get; set; } = [];
}
