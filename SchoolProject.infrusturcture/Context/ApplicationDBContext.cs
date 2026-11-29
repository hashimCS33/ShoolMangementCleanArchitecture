using Microsoft.EntityFrameworkCore;
using ShoolProject.Data.Entities;

namespace SchoolProject.infrusturcture.Data;

public class ApplicationDBContext : DbContext
{
    public DbSet<Departments> Departments {get ; set;}
    public DbSet<DepartmetSubject> DepartmentSubjects {get; set;}
    public DbSet<Student> Students {get; set;}
    public DbSet<StudentSubject> StudentSubjects {get; set;}
    public DbSet<Subject> Subjects {get; set;}

    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
        : base(options)
    {

        
        
    }
}
