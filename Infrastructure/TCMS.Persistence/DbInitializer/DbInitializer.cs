using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using TCMS.Domain.Contracts;
using TCMS.Domain.Entities;
using TCMS.Persistence.Context;

namespace TCMS.Persistence.DbInitializer;

public class DbInitializer(ApplicationContext context, ILogger<DbInitializer> logger): IDbInitializer
{
    public async Task InitializeAsync()
    {
        await context.Database.MigrateAsync();

        if (!context.Courses.Any())
        {
            List<Course> coursesData = [
                    new() {
                        Name = "Introduction to .NET 10",
                        Duration = "12 Weeks",
                        Description = "Master the basics of C# and the .NET ecosystem."
                    },
                    new() {
                        Name = "Database Design with PostgreSQL",
                        Duration = "8 Weeks",
                        Description = "Learn relational modeling and advanced SQL queries."
                    },
                    new() {
                        Name = "Web API Development",
                        Duration = "10 Weeks",
                        Description = "Build scalable RESTful services using ASP.NET Core."
                    },
                    new() {
                        Name = "Entity Framework Core Deep Dive",
                        Duration = "6 Weeks",
                        Description = "Advanced ORM techniques, performance tuning, and migrations."
                    },
                    new() {
                        Name = "Clean Architecture Patterns",
                        Duration = "4 Weeks",
                        Description = "Organizing large-scale applications for maintainability."
                    },
                    new() {
                        Name = "Frontend Integration with React",
                        Duration = "8 Weeks",
                        Description = "Connecting your .NET backend to modern frontend frameworks."
                    }
                ];
            await context.Courses.AddRangeAsync(coursesData);
            await context.SaveChangesAsync();
            logger.LogInformation("Courses data seeded successfully.");
        }

        if (!context.Students.Any())
        {
            List<Student> studentsData = [
                new() { Id = Guid.NewGuid(), FName = "John", LName = "Doe", Age = 21, Gender = Gender.Male, Address = "London" },
                new() { Id = Guid.NewGuid(), FName = "Jane", LName = "Smith", Age = 23, Gender = Gender.Female, Address = "Manchester" },
                new() { Id = Guid.NewGuid(), FName = "Ahmed", LName = "Ali", Age = 20, Gender = Gender.Male, Address = "Cairo" },
                new() { Id = Guid.NewGuid(), FName = "Sara", LName = "Hassan", Age = 22, Gender = Gender.Female, Address = "Alexandria" },
                new() { Id = Guid.NewGuid(), FName = "Omar", LName = "Zaid", Age = 24, Gender = Gender.Male, Address = "Giza" },
                new() { Id = Guid.NewGuid(), FName = "Mona", LName = "Sami", Age = 19, Gender = Gender.Female, Address = "Aswan" }
                ];
            await context.Students.AddRangeAsync(studentsData);
            await context.SaveChangesAsync();
            logger.LogInformation("Students seeded successfully.");
        }

        if (!context.Instructors.Any())
        {
            List<Instructor> instructorsData = [
                new() {
                    Id = Guid.NewGuid(),
                    Name = "Dr. Michael Smith",
                    Age = 45,
                    Gender = Gender.Male,
                    Address = "789 Academic Way, London",
                    Salary = 6500.50m
                },
                new() {
                    Id = Guid.NewGuid(),
                    Name = "Prof. Elena Rodriguez",
                    Age = 38,
                    Gender = Gender.Female,
                    Address = "12 High St, Manchester",
                    Salary = 7200.00m
                },
                new() {
                    Id = Guid.NewGuid(),
                    Name = "Dr. Robert Chen",
                    Age = 52,
                    Gender = Gender.Male,
                    Address = "44 University Plaza, Bristol",
                    Salary = 8100.25m
                },
                new() {
                    Id = Guid.NewGuid(),
                    Name = "Sarah Jenkins",
                    Age = 31,
                    Gender = Gender.Female,
                    Address = "90 College Road, Leeds",
                    Salary = 5400.75m
                }
            ];
            await context.Instructors.AddRangeAsync(instructorsData);
            await context.SaveChangesAsync();
            logger.LogInformation("Instructors seeded successfully.");
        }

        var courses = await context.Courses.ToListAsync();
        var students = await context.Students.Include(s => s.Courses).ToListAsync();
        var instructors = await context.Instructors.Include(i => i.Courses).ToListAsync();

        if (students.Any(s => s.Courses.Count == 0))
        {
            for (int i = 0; i < students.Count; i++)
            {
                var student = students[i];
                student.Courses.Add(courses[i % courses.Count]);
                student.Courses.Add(courses[(i + 1) % courses.Count]);
            }

            await context.SaveChangesAsync();
            logger.LogInformation("Student Courses data seeded successfully.");
        }

        if (instructors.Any(s => s.Courses.Count == 0))
        {
            for (int i = 0; i < instructors.Count; i++)
            {
                var instructor = instructors[i];
                instructor.Courses.Add(courses[i % courses.Count]);
            }

            await context.SaveChangesAsync();
            logger.LogInformation("Instructor Courses data seeded successfully.");
        }
    }
}
