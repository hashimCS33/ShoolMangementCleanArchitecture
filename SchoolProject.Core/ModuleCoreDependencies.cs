using System;
using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SchoolProject.Core.Behaviors;

namespace SchoolProject.Core;

public static class ModuleCoreDependencies
{
    public static IServiceCollection AddCoreDependencies(this IServiceCollection services)
   {
     //configurtion Mediator
      services.AddMediatR (cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
     //Configurtion of Automapper
     services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
      
     services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            // 
     services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

     return services;






   }

}
