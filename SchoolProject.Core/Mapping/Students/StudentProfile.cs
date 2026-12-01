using System;
using AutoMapper;
using SchoolProject.Core.Features.Students.Queries.Results;
using ShoolProject.Data.Entities;

namespace SchoolProject.Core.Mapping.Students;

public partial class StudentProfile : Profile
{
    public StudentProfile()
    {
       GetStudentListMapping();
       GetStudentByIDMapping();
       AddStudnetCommandMapping();
    }
}
