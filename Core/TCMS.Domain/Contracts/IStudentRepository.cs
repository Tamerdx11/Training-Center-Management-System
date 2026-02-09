using TCMS.Domain.Entities;

namespace TCMS.Domain.Contracts;

public interface IStudentRepository
{
    void Add(Student entity);
    void Remove(Student entity);
    void Update(Student entity);
    Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
}
