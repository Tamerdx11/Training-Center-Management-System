using AutoMapper;
using TCMS.Domain.Contracts;
using TCMS.Domain.Entities;
using TCMS.ServiceAbstraction;
using TCMS.Shared.DTOs.Students;

namespace TCMS.Service.Services;

public class StudentService(IUnitOfWork unitOfWork, IMapper mapper) : IStudentService
{
    public async Task<StudentDto?> CreateAsync(StudentCreateDto studentCreateDto, CancellationToken cancellationToken = default)
    {
        var newStudent = mapper.Map<Student>(studentCreateDto);

        unitOfWork.Students.Add(newStudent);

        var saved = await unitOfWork.SaveChangesAsync(cancellationToken);

        if (saved == 0) return null;

        return mapper.Map<StudentDto>(newStudent);
    }

    public async Task<int> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var student = await unitOfWork.Students.GetByIdAsync(id, cancellationToken);

        if (student is null) return 0;

        unitOfWork.Students.Remove(student);

        return await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<StudentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var students = await unitOfWork.Students.GetAllAsync(cancellationToken);

        return mapper.Map<IEnumerable<StudentDto>>(students);
    }

    public async Task<StudentDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var student = await unitOfWork.Students.GetByIdAsync(id, cancellationToken);

        if (student is null) return null;

        return mapper.Map<StudentDetailsDto>(student);
    }

    public async Task<int> UpdateAsync(Guid id, StudentUpdateDto studentUpdateDto, CancellationToken cancellationToken = default)
    {
        var student = await unitOfWork.Students.GetByIdAsync(id, cancellationToken);

        if (student is null) return 0;

        student.FName = studentUpdateDto.FName;
        student.LName = studentUpdateDto.LName;
        student.Address = studentUpdateDto.Address;

        unitOfWork.Students.Update(student);

        return await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
