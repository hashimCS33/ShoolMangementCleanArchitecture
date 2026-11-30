using System;
using Microsoft.EntityFrameworkCore;
using SchoolProject.infrusturcture.Abstracts;
using SchoolProject.infrusturcture.Data;
using ShoolProject.Data.Entities;

namespace SchoolProject.infrusturcture.Repositories;

public class StudentRepositories : IStudentRepositories
{
    #region 
    #endregion
    private readonly ApplicationDBContext _dbContext;

    public StudentRepositories(ApplicationDBContext dBContext)
    {
        _dbContext = dBContext;
    }
    public async Task<List<Student>> GetStudentsAsync()
    {
        return await _dbContext.Students.Include(x => x.Departments).ToListAsync();
    }

    
}
