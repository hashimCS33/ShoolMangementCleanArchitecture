using System;
using MediatR;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Students.Queries.Results;
using ShoolProject.Data.Entities;


namespace SchoolProject.Core.Features.Students.Queries.Handlers;

public class GetSudentListQuery : IRequest<Response<List<GetSudentListResponse>>>
{
    
}
