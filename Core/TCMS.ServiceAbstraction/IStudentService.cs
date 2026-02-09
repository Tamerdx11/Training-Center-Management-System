using TCMS.Shared.DTOs.Students;

namespace TCMS.ServiceAbstraction;

public interface IStudentService
{
    Task<IEnumerable<StudentDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<StudentDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<StudentDto?> CreateAsync(StudentCreateDto studentCreateDto, CancellationToken cancellationToken = default);
    Task<int> UpdateAsync(Guid id, StudentUpdateDto studentUpdateDto, CancellationToken cancellationToken = default);
    Task<int> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
