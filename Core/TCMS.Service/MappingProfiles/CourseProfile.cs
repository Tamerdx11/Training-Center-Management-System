using AutoMapper;
using TCMS.Domain.Entities;
using TCMS.Shared.DTOs.Courses;

namespace TCMS.Service.MappingProfiles;

internal class CourseProfile : Profile
{
    public CourseProfile()
    {
        CreateMap<Course, CourseDto>();
    }
}
