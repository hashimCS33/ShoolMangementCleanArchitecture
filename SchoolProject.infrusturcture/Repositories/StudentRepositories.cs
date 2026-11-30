using System;
using Microsoft.EntityFrameworkCore;
using SchoolProject.infrusturcture.Abstracts;
using SchoolProject.infrusturcture.Data;
using SchoolProject.infrusturcture.InfrusturctureBases;
using ShoolProject.Data.Entities;

namespace SchoolProject.infrusturcture.Repositories;

public class StudentRepositories : GenericRepositoryAsync<Student>,IStudentRepositories
{
    #region 
    private readonly DbSet<Student> _students;
    #endregion
    
    
    // _dbContext.Students is shrocast bay student 
    public StudentRepositories(ApplicationDBContext dBContext) : base(dBContext)
    {
        _students = dBContext.Set<Student>();
    }
    public async Task<List<Student>> GetStudentsAsync()
    {
        return await _students.Include(x => x.Departments).ToListAsync();
    }

    
}
