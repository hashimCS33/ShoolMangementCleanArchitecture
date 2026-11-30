using System;
using SchoolProject.infrusturcture.Abstracts;
using SchoolProject.Service.Abstracts;
using ShoolProject.Data.Entities;

namespace SchoolProject.Service.Implementations;

public class StudentService : IStudentService
{
    private readonly IStudentRepositories _studentRepositories;

    public StudentService(IStudentRepositories studentRepositories)
    {
        _studentRepositories = studentRepositories;
    }



    public async Task<List<Student>> GetStudentsAsync()
    {
       return await _studentRepositories.GetStudentsAsync();
    }
}
