using System;
using System.ComponentModel.DataAnnotations;
using MediatR;
using SchoolProject.Core.Bases;

namespace SchoolProject.Core.Features.Students.Commands.Models;

public class AddStudnetCommand : IRequest<Response<string>>
{
    [Required]
    public string? Name{get; set;}
     [Required]
    public string?  Address {get;set;}


   public string?  Phone {get;set;}

    public string? DepartmentId {get; set;}
}
