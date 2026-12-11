using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnionArcApp.Application.Interfaces.PersistenceContracts;
using OnionArcApp.Persistence.Interceptors;
using OnionArcApp.Persistence.Repositories;
using OnionArcApp.Persistence.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Persistence.Extensions
{
    public static class PersistenceRegistrations
    {
        public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<OnionArcApp.Persistence.Context.AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

                options.AddInterceptors(new AuditDbContextInterceptor());
            });


            services.AddScoped<IUnitOfWork,
                OnionArcApp.Persistence.UnitOfWork.UnitOfWork>();

            services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

        }
    }
}
