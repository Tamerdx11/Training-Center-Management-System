using TCMS.Shared.DTOs.Instructors;

namespace TCMS.Shared.DTOs.Courses;

public class CourseDto
{
    public string Name { get; set; } = default!;
    public string Duration { get; set; } = default!;
    public string Description { get; set; } = default!;
    public ICollection<InstructorDto> Instructors { get; set; } = [];
}
