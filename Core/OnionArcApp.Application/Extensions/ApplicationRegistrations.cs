using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using OnionArcApp.Application.Features.Categories.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Extensions
{
    public static class ApplicationRegistrations
    {
        public static void AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(ApplicationAssembly).Assembly);

            services.AddFluentValidationAutoValidation().AddValidatorsFromAssemblyContaining<ApplicationAssembly>();

            services.AddScoped<GetAllCategoriesQueryHandler>();
            services.AddScoped<CreateCategoryCommandHandler>();
            services.AddScoped<GetCategoryByIdQueryHandler>();
            services.AddScoped<UpdateCategoryCommandHandler>();
            services.AddScoped<RemoveCategoryCommandHandler>();

        }

    }
}
