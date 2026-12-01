using System;
using AutoMapper;
using SchoolProject.Core.Features.Students.Commands.Models;
using ShoolProject.Data.Entities;

namespace SchoolProject.Core.Mapping.Students;


public partial class StudentProfile : Profile
{
   public void AddStudnetCommandMapping()
    {
         CreateMap<AddStudnetCommand ,Student>()
         .ForMember(dest => dest.DID,opt => opt.MapFrom(src => src.DepartmentId));

    }

}
