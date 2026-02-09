using TCMS.Shared.DTOs.Courses;

namespace TCMS.Shared.DTOs.Students;

public class StudentDetailsDto
{
    public string FName { get; set; } = default!;
    public string LName { get; set; } = default!;
    public int Age { get; set; }
    public string Gender { get; set; } = default!;
    public string Address { get; set; } = default!;
    public ICollection<CourseDto> Courses { get; set; } = [];
}
