using System;
using Microsoft.EntityFrameworkCore;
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

    public  async Task<string> AddAsync(Student student)
    {
       // Cheack if the name is Exist or not

         var isExist = await _studentRepositories
        .GetTableNoTracking()
        .AnyAsync(x => x.Name == student.Name);

         if (isExist)
        return "Exist";
       //Added Student 
    //    if(student.StudID != null)
    //    student.StudID=null;
           
       await _studentRepositories.AddAsync(student);
       return "Success";

    }

    public async Task<Student> GetStudentByIDAsync(int id)
    {
     // var student = await _studentRepositories.GetByIdAsync(id);
      var student = _studentRepositories.GetTableNoTracking()
      .Include(x => x.Departments)
      .Where(x =>x.StudID.Equals(id))
      .FirstOrDefault();

      return student!;
    }

    public async Task<List<Student>> GetStudentsAsync()
    {
      return await _studentRepositories.GetStudentsAsync();
    }

    public async Task<bool> IsNameExistAsync(string name)
    {
        var studentResult = _studentRepositories.GetTableNoTracking().Where(x => x.Name.Equals(name)).FirstOrDefault();
        if(studentResult == null) return false;
        return true;
        
        
    }
}
