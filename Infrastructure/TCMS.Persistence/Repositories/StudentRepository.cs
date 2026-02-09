using Microsoft.EntityFrameworkCore;
using TCMS.Domain.Contracts;
using TCMS.Domain.Entities;
using TCMS.Persistence.Context;

namespace TCMS.Persistence.Repositories;

public class StudentRepository(ApplicationContext dbContext)
    : IStudentRepository
{
    private readonly DbSet<Student> _dbSet = dbContext.Set<Student>();
    public void Add(Student entity)
        => _dbSet.Add(entity);

    public async Task<IEnumerable<Student>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _dbSet.ToListAsync(cancellationToken);

    public async Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _dbSet.Include(x => x.Courses).ThenInclude(x => x.Instructors).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public void Remove(Student entity)
        => _dbSet.Remove(entity);

    public void Update(Student entity)
        => _dbSet.Update(entity);

    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await dbContext.SaveChangesAsync(cancellationToken) > 0;
}
