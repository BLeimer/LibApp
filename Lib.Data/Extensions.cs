using Lib.Data.Repository;
using LIb.Core.Common;
using LIb.Core.Interfaces;
using LIb.Core.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lib.Data
{
    public static class Extensions
    {
        public static IServiceCollection SetupServices(this IServiceCollection services, string connectionString)
        {
            //services.AddScoped<IAuthorService, AuthorService>();
            //services.AddScoped<IBookService, BookService>();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));


            return services;
        }
    }
}
