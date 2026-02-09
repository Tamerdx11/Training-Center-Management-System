using AutoMapper;
using TCMS.Domain.Entities;
using TCMS.Shared.DTOs.Students;

namespace TCMS.Service.MappingProfiles;

public class StudentProfile : Profile
{
    public StudentProfile()
    {
        CreateMap<Student, StudentDto>().ReverseMap();

        CreateMap<Student, StudentDetailsDto>();

        CreateMap<StudentCreateDto, Student>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => Enum.Parse<Gender>(s.Gender)));
    }
}
