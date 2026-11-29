using SchoolProject.Service.Abstracts;
using SchoolProject.infrusturcture.Abstracts;
using ShoolProject.Data.Entities;

namespace SchoolProject.Service.Services;

public sealed class StudentService : IStudentService
{
    private readonly IStudentRepositories _studentRepositories;

    public StudentService(IStudentRepositories studentRepositories)
    {
        _studentRepositories = studentRepositories;
    }

    public Task<List<Student>> GetStudentsAsync()
    {
        return _studentRepositories.GetStudentsAsync();
    }
}
