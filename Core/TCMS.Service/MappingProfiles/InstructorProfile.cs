using AutoMapper;
using TCMS.Domain.Entities;
using TCMS.Shared.DTOs.Instructors;

namespace TCMS.Service.MappingProfiles;

internal class InstructorProfile : Profile
{
    public InstructorProfile()
    {
        CreateMap<Instructor, InstructorDto>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()));
    }
}
