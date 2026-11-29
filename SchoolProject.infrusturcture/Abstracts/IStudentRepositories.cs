using System;
using ShoolProject.Data.Entities;

namespace SchoolProject.infrusturcture.Abstracts;

public interface IStudentRepositories
{
   public Task<List<Student>> GetStudentsAsync();

}
