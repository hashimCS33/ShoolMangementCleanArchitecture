using System;
using AutoMapper;
using MediatR;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.infrusturcture.Abstracts;
using SchoolProject.Service.Abstracts;
using ShoolProject.Data.Entities;

namespace SchoolProject.Core.Features.Students.Commands.Handlers;

public class StudnetCommandHandler : ResponseHandler,
 IRequestHandler<AddStudnetCommand, Response<string>>
{
    private readonly IStudentService _studentService;
     private readonly IMapper _mapper;

    public StudnetCommandHandler(IStudentService studentService, IMapper mapper)
    {
        _studentService = studentService;
        _mapper = mapper;
    }



    public  async Task<Response<string>> Handle(AddStudnetCommand request, CancellationToken cancellationToken)
    {
        // mapping Between request and student 
        var studentmapper = _mapper.Map<Student>(request);
        // add 
        var result = await _studentService.AddAsync(studentmapper);
        //cheack Condition
        if(result == "Exist") return UnprocessableEntity<string>("Name is Exist");
        //retrun response
        else if (result == "Success") return Created("Added Sussessfully");
        else return BadRequest<string>();
        
    }
}
