namespace TCMS.Shared.DTOs.Students;

public class StudentDto
{
    public Guid Id { get; set; } = default!;
    public string FName { get; set; } = default!;
    public string LName { get; set; } = default!;
    public int Age { get; set; }
    public string Gender { get; set; } = default!;
    public string Address { get; set; } = default!;
}
