using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Reflection;
using TCMS.Domain.Entities;

namespace TCMS.Persistence.Context;

public class ApplicationContext(DbContextOptions<ApplicationContext> options) 
    : DbContext(options)
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<Course> Courses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    
}
