using Microsoft.AspNetCore.Mvc;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Core.Features.Students.Queries.Handlers;
using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Service.Abstracts;
using ShoolMangementCleanArchitecture.Base;

using ShoolProject.Data.AppMetaData;
using ShoolProject.Data.Entities;

namespace SchoolProject.Api.Controllers;

[ApiController]

public sealed class StudentsController : AppControllerBase
{

   
    [HttpGet(Router.StudentRouting.List)]
    public async Task<IActionResult> GetStudentList()
    {
       var response = await Mediator.Send(new GetSudentListQuery());

       return NewResult(response);
    }
    //http /fgfgd/3
    [HttpGet(Router.StudentRouting.GetByID)]
     public async Task<IActionResult> GetByIdStudent([FromRoute] int id)
    {
       var response = await Mediator.Send(new GetStudentByIDQuery(id));

       return NewResult(response);
    }

    [HttpPost(Router.StudentRouting.Create)]
    public async Task<IActionResult> Create ([FromBody] AddStudnetCommand command)
    {
        var response = await Mediator.Send(command);
        return NewResult(response);
    }


   
}
