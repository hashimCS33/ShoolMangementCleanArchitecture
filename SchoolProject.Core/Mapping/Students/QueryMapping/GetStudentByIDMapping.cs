using System;
using SchoolProject.Core.Features.Students.Queries.Results;
using ShoolProject.Data.Entities;

namespace SchoolProject.Core.Mapping.Students;

public partial class StudentProfile
{
    public void GetStudentByIDMapping()
    {
         CreateMap<Student,GetSingleStudentResponse>()
         .ForMember(dest => dest.DepartmentName,opt => opt.MapFrom(src => src.Departments.DName));
        
    }

}
