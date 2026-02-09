using Microsoft.EntityFrameworkCore;
using TCMS.Domain.Contracts;
using TCMS.Domain.Entities;
using TCMS.Persistence.Context;

namespace TCMS.Persistence.Repositories;

public class UnitOfWork(ApplicationContext dbContext) : IUnitOfWork
{
    private IStudentRepository? _studentRepository;

    public IStudentRepository Students =>
        _studentRepository ??= new StudentRepository(dbContext);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await dbContext.SaveChangesAsync(cancellationToken);
}
