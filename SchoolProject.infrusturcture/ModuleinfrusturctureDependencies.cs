using System;
using Microsoft.Extensions.DependencyInjection;
using SchoolProject.infrusturcture.Abstracts;
using SchoolProject.infrusturcture.Repositories;

namespace SchoolProject.infrusturcture;

public static  class ModuleInfrusturctureDependencies
{

   public static IServiceCollection AddInfrusturctureDependencies(this IServiceCollection services)
   {
      services.AddTransient<IStudentRepositories,StudentRepositories>();
      return services;
   }
}
