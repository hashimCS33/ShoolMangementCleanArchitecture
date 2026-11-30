using System;
using MediatR;
using SchoolProject.Service.Abstracts;
using ShoolProject.Data.Entities;

namespace SchoolProject.Core.Features.Students.Queries.Handlers;

public class StudentHandler : IRequestHandler<GetSudentListQuery, List<Student>>
{
    #region field
    private readonly IStudentService _studentService;
    #endregion


    #region Constructors
    public StudentHandler(IStudentService studentService)
    {
        _studentService = studentService;
    }
    #endregion

    #region  Handle Functions
  
    public async Task<List<Student>> Handle(GetSudentListQuery request, CancellationToken cancellationToken)
    {
       return await _studentService.GetStudentsAsync();
    }
    #endregion
}
