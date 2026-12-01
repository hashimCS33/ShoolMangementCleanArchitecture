using MediatR;

using Microsoft.AspNetCore.Mvc;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Core.Features.Students.Queries.Handlers;
using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Service.Abstracts;
using ShoolProject.Data.AppMetaData;
using ShoolProject.Data.Entities;

namespace SchoolProject.Api.Controllers;

[ApiController]

public sealed class StudentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StudentsController(IMediator mediator)
    {
        _mediator =mediator;
    }

    [HttpGet(Router.StudentRouting.List)]
    public async Task<IActionResult> GetStudentList()
    {
       var response = await _mediator.Send(new GetSudentListQuery());

       return Ok(response);
    }
    //http /fgfgd/3
    [HttpGet(Router.StudentRouting.GetByID)]
     public async Task<IActionResult> GetByIdStudent([FromRoute] int id)
    {
       var response = await _mediator.Send(new GetStudentByIDQuery(id));

       return Ok(response);
    }

    [HttpPost(Router.StudentRouting.Create)]
    public async Task<IActionResult> Create ([FromBody] AddStudnetCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }


   
}
