using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Threading.Tasks;
using TCMS.Domain.Contracts;
using TCMS.Persistence.Context;
using TCMS.Persistence.DbInitializer;
using TCMS.Persistence.Repositories;
using TCMS.Service.Services;
using TCMS.Service.Validators.Students;
using TCMS.ServiceAbstraction;
using Training_Center_Management_System.Handlers;

namespace Training_Center_Management_System
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            // * 
            builder.Services.AddValidatorsFromAssemblyContaining<StudentCreateDtoValidator>();
            builder.Services.AddScoped<IDbInitializer, DbInitializer>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddAutoMapper(typeof(StudentService).Assembly);
            builder.Services.AddExceptionHandler<ExceptionHandler>();
            builder.Services.AddDbContext<ApplicationContext>(options => 
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("SQLConnection"));
            });
            // * 
            var app = builder.Build();

            using var scope = app.Services.CreateScope();
            var initializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
            await initializer.InitializeAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
