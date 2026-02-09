namespace TCMS.Shared.DTOs.Instructors;

public class InstructorDto
{
    public string Name { get; set; } = default!;
    public short Age { get; set; }
    public string Gender { get; set; } = default!;
    public string Address { get; set; } = default!;
    public decimal Salary { get; set; }
}
