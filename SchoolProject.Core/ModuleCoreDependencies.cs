using System;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace SchoolProject.Core;

public static class ModuleCoreDependencies
{
    public static IServiceCollection AddCoreDependencies(this IServiceCollection services)
   {
     //configurtion Mediator
      services.AddMediatR (cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
     //Configurtion of Automapper
     services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
      return services;
   }

}
