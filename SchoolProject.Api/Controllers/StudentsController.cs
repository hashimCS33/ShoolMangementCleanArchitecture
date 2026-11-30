using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolProject.Core.Features.Students.Queries.Handlers;
using SchoolProject.Service.Abstracts;
using ShoolProject.Data.Entities;

namespace SchoolProject.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StudentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StudentsController(IMediator mediator)
    {
        _mediator =mediator;
    }

    [HttpGet("/Student/List")]
    public async Task<IActionResult> GetStudentList()
    {
       var response = await _mediator.Send(new GetSudentListQuery());

       return Ok(response);
    }

   
}
