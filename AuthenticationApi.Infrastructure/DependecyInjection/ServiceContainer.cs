using AuthenticationApi.Application.Interfaces;
using AuthenticationApi.Infrastructure.Data;
using AuthenticationApi.Infrastructure.Repositories;
using eCommerce.SharedLibrary.DepedencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationApi.Infrastructure.DependecyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration config)
        {
            //Add database
            //JWT Add Authentication

            SharedServiceContainer.AddSharedService<AuthenticationDbContext>(services, config, config["MySerilog:FileName"]!);
            //Add Dependency Injection
            services.AddScoped<IUser , UserRepository>();
            return services;
        }
        public static IApplicationBuilder UserInfrastructurePolicy(this IApplicationBuilder app)
        {
            // Register middleware such as:
            // Global Exception: Handle external error.
            // Listen Only Api  : Block all outsider call .

            SharedServiceContainer.UseSharedPolicies(app);
            return app;
        }
    }
}
