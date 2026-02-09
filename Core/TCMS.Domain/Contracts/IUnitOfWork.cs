using TCMS.Domain.Entities;

namespace TCMS.Domain.Contracts;

public interface IUnitOfWork
{
    IStudentRepository Students { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
