using System;
using FluentValidation;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Students.Commands.Validation;

public class AddStudnetValidator : AbstractValidator<AddStudnetCommand>
{
   private readonly IStudentService _studentService;

    public AddStudnetValidator(IStudentService studentService)
    {
        _studentService = studentService;
        ApplyValidationRules();
        ApplyCustomValidationRules();
    }

    public void ApplyValidationRules()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        RuleFor(x => x.Address).NotEmpty().WithMessage("Address is required.");
        RuleFor(x => x.Phone).NotEmpty().WithMessage("Phone is required.");
        RuleFor(x => x.DepartmentId).NotEmpty().WithMessage("DepartmentId is required.");
    }
     public async Task ApplyCustomValidationRules()
    {   
   
        RuleFor(x => x.Name)
            .MustAsync(async (name, cancellationToken) => !await _studentService.IsNameExistAsync(name)).WithMessage("Name already exists.");
           
        

    }
   
}
