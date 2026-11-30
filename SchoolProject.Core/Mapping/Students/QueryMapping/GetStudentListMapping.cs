using System;
using SchoolProject.Core.Features.Students.Queries.Results;
using ShoolProject.Data.Entities;

namespace SchoolProject.Core.Mapping.Students;

public partial class StudentProfile
{
    public void GetStudentListMapping()
    {
         CreateMap<Student,GetSudentListResponse>()
         .ForMember(dest => dest.DepartmentName,opt => opt.MapFrom(src => src.Departments.DName));

    }
}
