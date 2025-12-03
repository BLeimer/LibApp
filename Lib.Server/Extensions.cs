using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using AutoMapper;
using FluentValidation.AspNetCore;
using FluentValidation;

namespace Lib.Server
{
    public  static class Extensions
    {
        public static IServiceCollection SetupServerServices(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            services.AddFluentValidationAutoValidation();
            services.AddFluentValidationClientsideAdapters();

            // ❗ Registrar validators
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // o si los tienes en varios proyectos:
            // services.AddValidatorsFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());



            return services;
        }
    }
}
