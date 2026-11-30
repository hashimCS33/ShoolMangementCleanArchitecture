using System;
using AutoMapper;
using MediatR;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Students.Models;
using SchoolProject.Core.Features.Students.Queries.Results;
using SchoolProject.Service.Abstracts;
using ShoolProject.Data.Entities;

namespace SchoolProject.Core.Features.Students.Queries.Handlers;

public class StudentHandler :ResponseHandler,IRequestHandler<GetSudentListQuery, Response<List<GetSudentListResponse>>>
{
    #region field
    private readonly IStudentService _studentService;
    private readonly IMapper _mapper;
    #endregion


    #region Constructors
    public StudentHandler(IStudentService studentService,IMapper mapper)
    {
        _studentService = studentService;
        _mapper = mapper;
    }
    #endregion

    #region  Handle Functions

    public async Task<Response<List<GetSudentListResponse>>> Handle(GetSudentListQuery request, CancellationToken cancellationToken)
    {
      var StudentList =  await _studentService.GetStudentsAsync();
      var StudentListMapper = _mapper.Map<List<GetSudentListResponse>>(StudentList);
      return Success (StudentListMapper);
    }
    #endregion
}
