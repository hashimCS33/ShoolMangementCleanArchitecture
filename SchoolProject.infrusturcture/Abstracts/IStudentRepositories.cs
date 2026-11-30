using System;
using SchoolProject.infrusturcture.InfrusturctureBases;
using ShoolProject.Data.Entities;

namespace SchoolProject.infrusturcture.Abstracts;

public interface IStudentRepositories : IGenericRepositoryAsync<Student>
{
   public Task<List<Student>> GetStudentsAsync();

}
